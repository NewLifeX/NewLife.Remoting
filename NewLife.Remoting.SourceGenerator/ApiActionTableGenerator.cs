using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace NewLife.SourceGenerator;

/// <summary>Api 动作静态表生成器。扫描 <c>ApiServer.Register&lt;T&gt;()</c> 等控制器注册调用点，
/// 为 T 的动作方法生成「强类型调用委托」与「流式泵」注册；同时报告 NativeAOT 下会静默降级的调用写法（NLREM0001~0004）</summary>
/// <remarks>
/// <para>生成物以 <c>[ModuleInitializer]</c> 注册进 <c>NewLife.Remoting.ApiActionTable</c>，
/// 运行期命中时零反射调用、零表达式编译；未命中（非泛型注册入口、重载、ref/out/params、
/// 生成代码不可访问的私有/受保护成员、跨程序集成员等）自动回退原有表达式编译与反射路径，运行语义不变。</para>
/// <para>私有/受保护成员无法从生成代码直接调用，故不在本生成器覆盖范围内，由 <c>Register&lt;TService&gt;()</c>
/// 的保留注解保证其元数据不被裁剪，运行期走反射调用。</para>
/// <para>值类型 <c>IAsyncEnumerable&lt;T&gt;</c> 的元素类型在此静态扎根，避免 NativeAOT 下不可用的运行期泛型实例化。</para>
/// </remarks>
[Generator(LanguageNames.CSharp)]
public sealed class ApiActionTableGenerator : IIncrementalGenerator
{
    #region 常量
    private const String RegisterMethodName = "Register";
    private const String HostNamespace = "NewLife.Remoting";
    private const String ApiAttributeName = "NewLife.Remoting.ApiAttribute";
    private const String AsyncEnumerableName = "IAsyncEnumerable";
    private const String AsyncEnumerableNamespace = "System.Collections.Generic";
    private const String TaskNamespace = "System.Threading.Tasks";
    #endregion

    #region 生成入口
    /// <summary>初始化增量生成管线</summary>
    /// <param name="context">生成上下文</param>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var candidates = context.SyntaxProvider
            .CreateSyntaxProvider(IsCandidate, Extract)
            .Where(static x => !x.IsDefaultOrEmpty)
            .SelectMany(static (x, _) => x);

        var combined = context.CompilationProvider.Combine(candidates.Collect());

        context.RegisterSourceOutput(combined, static (spc, pair) => Emit(spc, pair.Left, pair.Right));

        // AOT 诊断通道：与生成通道分离，仅定位「JIT 可用、AOT 静默降级」的调用写法
        var diagnostics = context.SyntaxProvider
            .CreateSyntaxProvider(IsCandidate, Diagnose)
            .Where(static x => !x.IsDefaultOrEmpty)
            .SelectMany(static (x, _) => x);

        var objectResults = context.SyntaxProvider
            .CreateSyntaxProvider(IsDiagnosticCandidate, DiagnoseObjectResult)
            .Where(static x => !x.IsDefaultOrEmpty)
            .SelectMany(static (x, _) => x);

        context.RegisterSourceOutput(diagnostics.Collect(), static (spc, items) => ReportDiagnostics(spc, items));
        context.RegisterSourceOutput(objectResults.Collect(), static (spc, items) => ReportDiagnostics(spc, items));
    }
    #endregion

    #region 提取
    // 廉价语法谓词：只放行名为 Register 的调用——泛型入口（单个类型实参）或实例入口（两个实参）
    private static Boolean IsCandidate(SyntaxNode node, CancellationToken token)
    {
        if (node is not InvocationExpressionSyntax inv) return false;

        SimpleNameSyntax? name = inv.Expression switch
        {
            MemberAccessExpressionSyntax member => member.Name,
            SimpleNameSyntax simple => simple,
            _ => null,
        };
        if (name is null || name.Identifier.Text != RegisterMethodName) return false;

        if (name is GenericNameSyntax g && g.TypeArgumentList.Arguments.Count == 1) return true;

        return inv.ArgumentList.Arguments.Count == 2;
    }

    // 语法谓词（诊断通道）：放行「泛型返回类型为 Object」的调用，如 InvokeAsync<Object>(...)
    private static Boolean IsDiagnosticCandidate(SyntaxNode node, CancellationToken token)
    {
        if (node is not InvocationExpressionSyntax inv) return false;
        if (inv.Expression is not MemberAccessExpressionSyntax { Name: GenericNameSyntax g }) return false;

        var arg = g.TypeArgumentList.Arguments.FirstOrDefault();
        if (arg == null) return false;

        var text = arg.ToString();
        return text is "Object" or "object" or "Object?" or "object?";
    }

    // 语义提取：确认是 NewLife.Remoting 的控制器注册入口，取控制器/方法并生成注册行
    // 未命中时返回空数组而不是 default：default(ImmutableArray) 一被枚举就抛异常，会让整次编译零产物
    private static ImmutableArray<String> Extract(GeneratorSyntaxContext context, CancellationToken token)
    {
        var inv = (InvocationExpressionSyntax)context.Node;
        var model = context.SemanticModel;
        if (model.GetSymbolInfo(inv, token).Symbol is not IMethodSymbol method) return ImmutableArray<String>.Empty;
        if (method.Name != RegisterMethodName) return ImmutableArray<String>.Empty;
        if (!IsRegisterEntry(method.ContainingType)) return ImmutableArray<String>.Empty;

        // 泛型入口 Register<TService>()：注册控制器全部动作
        if (method.TypeArguments.Length == 1)
        {
            if (method.TypeArguments[0] is not INamedTypeSymbol controller) return ImmutableArray<String>.Empty;

            return BuildFragment(controller, model.Compilation);
        }

        // 实例入口 Register(controller, "Method")：只注册指定方法。
        // 该方法签名通常无法静态保留（宽面入口），生成器在此静态引用目标方法，使其在裁剪与 AOT 下不被移除
        if (method.Parameters.Length != 2 || inv.ArgumentList.Arguments.Count != 2) return ImmutableArray<String>.Empty;

        var nameValue = model.GetConstantValue(inv.ArgumentList.Arguments[1].Expression);
        if (!nameValue.HasValue || nameValue.Value is not String methodName || methodName.Length == 0) return ImmutableArray<String>.Empty;

        var controllerType = ResolveControllerType(inv.ArgumentList.Arguments[0].Expression, model);
        if (controllerType == null) return ImmutableArray<String>.Empty;

        return BuildSingleMethod(controllerType, methodName, model.Compilation);
    }

    // 解析注册目标类型：支持直接传实例与 typeof(X)；传 Type 变量时无法静态确定，返回 null
    private static INamedTypeSymbol? ResolveControllerType(ExpressionSyntax expression, SemanticModel model)
    {
        if (expression is TypeOfExpressionSyntax typeOf) return model.GetTypeInfo(typeOf.Type).Type as INamedTypeSymbol;

        var type = model.GetTypeInfo(expression).Type;
        if (type == null || type.SpecialType == SpecialType.System_Object) return null;

        // System.Type 变量：运行期才知目标类型
        if (type is INamedTypeSymbol named && named.Name == "Type" && named.ContainingNamespace?.ToDisplayString() == "System") return null;

        return type as INamedTypeSymbol;
    }

    // 注册入口：ApiServer.Register<T>() 或 IApiManager/ApiManager.Register<T>()
    private static Boolean IsRegisterEntry(INamedTypeSymbol? type)
    {
        if (type == null) return false;
        if (type.ContainingNamespace?.ToDisplayString() != HostNamespace) return false;

        if (type.Name is "ApiServer" or "IApiManager" or "ApiManager") return true;

        return type.AllInterfaces.Any(i => i.Name == "IApiManager" && i.ContainingNamespace?.ToDisplayString() == HostNamespace);
    }
    #endregion

    #region 构建
    // 为控制器生成注册行：动作调用委托 + 值类型流式泵
    private static ImmutableArray<String> BuildFragment(INamedTypeSymbol controller, Compilation compilation)
    {
        var builder = ImmutableArray.CreateBuilder<String>();

        if (controller.TypeKind != TypeKind.Class || controller.IsStatic || controller.IsAbstract) return builder.ToImmutable();
        if (controller.IsUnboundGenericType) return builder.ToImmutable();
        if (controller.TypeArguments.Any(e => e is ITypeParameterSymbol)) return builder.ToImmutable();
        if (!compilation.IsSymbolAccessibleWithin(controller, compilation.Assembly)) return builder.ToImmutable();

        var typeName = controller.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        var requireApi = HasApiAttribute(controller, true);

        // 收集候选动作：规则与 ApiManager.RegisterAll 保持一致。
        // 派生类重写基类成员时只保留最派生的一个；同名而非重写关系（new 隐藏、重载）整体跳过，
        // 避免与原反射路径的「首个匹配」产生歧义
        var byName = new Dictionary<String, IMethodSymbol>(StringComparer.OrdinalIgnoreCase);
        var duplicates = new HashSet<String>(StringComparer.OrdinalIgnoreCase);
        for (var current = controller; current != null && current.SpecialType != SpecialType.System_Object; current = current.BaseType)
        {
            foreach (var member in current.GetMembers())
            {
                if (member is not IMethodSymbol m) continue;
                if (m.MethodKind != MethodKind.Ordinary || m.IsImplicitlyDeclared) continue;
                if (m.IsGenericMethod) continue;
                if (!IsExposed(m, requireApi)) continue;

                if (IsOverriddenBy(byName.Values, m)) continue;

                if (byName.TryGetValue(m.Name, out var exist))
                {
                    if (!SymbolEqualityComparer.Default.Equals(exist, m)) duplicates.Add(m.Name);
                }
                else
                    byName[m.Name] = m;
            }
        }

        foreach (var name in byName.Keys.OrderBy(e => e, StringComparer.Ordinal))
        {
            if (duplicates.Contains(name)) continue;

            var m = byName[name];
            var call = BuildCall(m, typeName, compilation);
            if (call == null) continue;

            builder.Add($"global::NewLife.Remoting.ApiActionTable.RegisterInvoker(typeof({typeName}), \"{name}\", {call});");

            AppendSignatureLines(builder, m);
        }

        return builder.ToImmutable();
    }

    // 为实例入口 Register(controller, "Method") 生成注册行：只注册指定方法
    private static ImmutableArray<String> BuildSingleMethod(INamedTypeSymbol controller, String methodName, Compilation compilation)
    {
        var builder = ImmutableArray.CreateBuilder<String>();

        if (controller.TypeKind != TypeKind.Class || controller.IsStatic || controller.IsAbstract) return builder.ToImmutable();
        if (controller.IsUnboundGenericType) return builder.ToImmutable();
        if (controller.TypeArguments.Any(e => e is ITypeParameterSymbol)) return builder.ToImmutable();
        if (!compilation.IsSymbolAccessibleWithin(controller, compilation.Assembly)) return builder.ToImmutable();

        // 按名称查找方法（派生类优先，重写只取最派生的一个）；重载或缺失时跳过，交由原反射路径
        IMethodSymbol? found = null;
        for (var current = controller; current != null && current.SpecialType != SpecialType.System_Object; current = current.BaseType)
        {
            foreach (var member in current.GetMembers(methodName))
            {
                if (member is not IMethodSymbol m) continue;
                if (m.MethodKind != MethodKind.Ordinary || m.IsImplicitlyDeclared || m.IsGenericMethod) continue;

                if (found != null)
                {
                    if (IsOverriddenBy([found], m)) continue;

                    return builder.ToImmutable();
                }

                found = m;
            }
        }
        if (found == null) return builder.ToImmutable();

        var typeName = controller.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        var call = BuildCall(found, typeName, compilation);
        if (call == null) return builder.ToImmutable();

        builder.Add($"global::NewLife.Remoting.ApiActionTable.RegisterInvoker(typeof({typeName}), \"{found.Name}\", {call});");

        AppendSignatureLines(builder, found);

        return builder.ToImmutable();
    }

    // 追加签名相关的登记：入参/返回类型的成员保留与值类型流式泵
    private static void AppendSignatureLines(ImmutableArray<String>.Builder builder, IMethodSymbol m)
    {
        // 入参与返回类型的成员保留：运行时类型 JSON 绑定在裁剪与 AOT 下需要公开无参构造与公开成员
        foreach (var t in GetSignatureTypes(m))
        {
            var tn = t.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            builder.Add($"global::NewLife.Remoting.ApiActionTable.Preserve(typeof({tn}));");
        }

        // 流式泵：值类型元素在 AOT 下无法运行期泛型实例化，这里编译期静态扎根
        var element = GetStreamElementType(m.ReturnType);
        if (element != null && element.IsValueType && element.TypeKind != TypeKind.TypeParameter)
        {
            var elementName = element.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            builder.Add($"global::NewLife.Remoting.ApiActionTable.RegisterStreamPump(typeof({elementName}), global::NewLife.Remoting.ApiStreamPump.PumpAsync<{elementName}>);");
        }
    }

    // 暴露规则与 ApiManager.RegisterAll 的绑定标志一致：
    // 有 [Api] 的控制器要求方法自身带 [Api]（公开/非公开/实例/静态均可），否则取公开实例方法
    private static Boolean IsExposed(IMethodSymbol m, Boolean requireApi)
        => requireApi ? HasApiAttribute(m, false) : m.DeclaredAccessibility == Accessibility.Public && !m.IsStatic;

    // 生成强类型调用委托；无法用委托安全表达时返回 null，交由反射回退
    private static String? BuildCall(IMethodSymbol m, String typeName, Compilation compilation)
    {
        if (!compilation.IsSymbolAccessibleWithin(m, compilation.Assembly)) return null;
        if (m.ReturnsByRef || m.ReturnsByRefReadonly) return null;
        if (IsUnsupported(m.ReturnType)) return null;

        foreach (var p in m.Parameters)
        {
            if (p.RefKind != RefKind.None) return null;
            if (p.IsParams) return null;
            if (IsUnsupported(p.Type)) return null;
        }

        var args = String.Join(", ", m.Parameters.Select((p, i) =>
        {
            var pn = p.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            return p.Type.IsValueType
                ? $"(args[{i}] == null ? default({pn}) : ({pn})args[{i}]!)"
                : $"({pn})args[{i}]!";
        }));

        var target = m.IsStatic ? $"{typeName}.{m.Name}" : $"(({typeName})instance!).{m.Name}";
        var call = $"{target}({args})";

        return m.ReturnsVoid ? $"(instance, args) => {{ {call}; return null; }}" : $"(instance, args) => {call}";
    }

    // 指针、函数指针、ref struct 等无法装箱或无法在委托签名中表达的类型
    private static Boolean IsUnsupported(ITypeSymbol type)
    {
        if (type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer) return true;
        if (type is IArrayTypeSymbol array && IsUnsupported(array.ElementType)) return true;
        if (type.IsRefLikeType) return true;

        return false;
    }

    // 派生类重写基类成员时，基类声明不再单独登记
    private static Boolean IsOverriddenBy(IEnumerable<IMethodSymbol> existing, IMethodSymbol baseMethod)
    {
        foreach (var item in existing)
        {
            for (var o = item.OverriddenMethod; o != null; o = o.OverriddenMethod)
            {
                if (SymbolEqualityComparer.Default.Equals(o, baseMethod)) return true;
            }
        }

        return false;
    }

    // 取 IAsyncEnumerable<T> 的元素类型，兼容 Task<IAsyncEnumerable<T>>
    private static ITypeSymbol? GetStreamElementType(ITypeSymbol returnType)
    {
        var t = UnwrapTask(returnType);

        if (t is INamedTypeSymbol { IsGenericType: true } seq
            && seq.Name == AsyncEnumerableName
            && seq.ContainingNamespace?.ToDisplayString() == AsyncEnumerableNamespace
            && seq.TypeArguments.Length == 1)
            return seq.TypeArguments[0];

        return null;
    }

    // 取动作签名中需要保留成员的具名类型：各入参类型（含数组元素）与解包后的返回类型
    private static IEnumerable<ITypeSymbol> GetSignatureTypes(IMethodSymbol m)
    {
        var seen = new HashSet<String>(StringComparer.Ordinal);

        foreach (var p in m.Parameters)
        {
            var t = UnwrapArray(p.Type);
            if (IsPreservable(t) && seen.Add(t.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)))
                yield return t;
        }

        var rt = UnwrapArray(GetStreamElementType(m.ReturnType) ?? UnwrapTask(m.ReturnType));
        if (IsPreservable(rt) && seen.Add(rt.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)))
            yield return rt;
    }

    // 数组类型本身无需保留，其元素类型才是运行时类型 JSON 绑定的目标
    private static ITypeSymbol UnwrapArray(ITypeSymbol type)
        => type is IArrayTypeSymbol array ? UnwrapArray(array.ElementType) : type;

    // 只需为具名非 BCL 类型保留成员；基元类型、字符串、数组等无需处理
    private static Boolean IsPreservable(ITypeSymbol type)
    {
        if (type is not INamedTypeSymbol named) return false;
        if (named.SpecialType != SpecialType.None) return false;
        if (named.TypeKind is not (TypeKind.Class or TypeKind.Struct or TypeKind.Interface)) return false;
        if (named.TypeArguments.Any(e => e is ITypeParameterSymbol)) return false;

        return named.ContainingNamespace?.ToDisplayString() is not ("System" or "System.Collections" or "System.Collections.Generic");
    }

    // 解包 Task<T>
    private static ITypeSymbol UnwrapTask(ITypeSymbol returnType)
    {
        if (returnType is INamedTypeSymbol { IsGenericType: true } task
            && task.Name == "Task"
            && task.ContainingNamespace?.ToDisplayString() == TaskNamespace
            && task.TypeArguments.Length == 1)
            return task.TypeArguments[0];

        return returnType;
    }

    // 是否带 [Api]；inherit 为 true 时沿基类链查找（对齐 Type.GetCustomAttribute<T>(inherit: true)）
    private static Boolean HasApiAttribute(ISymbol symbol, Boolean inherit)
    {
        for (var t = symbol as INamedTypeSymbol; t != null; t = inherit ? t.BaseType : null)
        {
            if (t.GetAttributes().Any(e => e.AttributeClass?.ToDisplayString() == ApiAttributeName)) return true;

            if (!inherit) break;
        }

        if (symbol is IMethodSymbol)
            return symbol.GetAttributes().Any(e => e.AttributeClass?.ToDisplayString() == ApiAttributeName);

        return false;
    }
    #endregion

    #region 诊断
    // 诊断通道的语义提取：只判定「运行期才确定注册目标/方法名」的调用点，不产出代码
    private static ImmutableArray<Diagnostic> Diagnose(GeneratorSyntaxContext context, CancellationToken token)
    {
        var inv = (InvocationExpressionSyntax)context.Node;
        var model = context.SemanticModel;
        if (model.GetSymbolInfo(inv, token).Symbol is not IMethodSymbol method) return ImmutableArray<Diagnostic>.Empty;
        if (method.Name != RegisterMethodName) return ImmutableArray<Diagnostic>.Empty;
        if (!IsRegisterEntry(method.ContainingType)) return ImmutableArray<Diagnostic>.Empty;

        // 泛型入口 Register<TService>()：类型由类型实参给出，保留要求可静态传导，无需诊断
        if (method.TypeArguments.Length == 1) return ImmutableArray<Diagnostic>.Empty;

        if (method.Parameters.Length != 2 || inv.ArgumentList.Arguments.Count != 2) return ImmutableArray<Diagnostic>.Empty;

        var controllerArg = inv.ArgumentList.Arguments[0].Expression;
        var controllerType = model.GetTypeInfo(controllerArg).Type;
        var isRuntimeType = controllerArg is not TypeOfExpressionSyntax
            && controllerType is INamedTypeSymbol { Name: "Type" } sys
            && sys.ContainingNamespace?.ToDisplayString() == "System";

        if (isRuntimeType)
            return ImmutableArray.Create(Diagnostic.Create(AotDiagnosticDescriptors.RuntimeTypeRegister, controllerArg.GetLocation()));

        // 方法名不是编译期常量：生成器无法静态引用目标方法，AOT 下可能被裁剪
        var nameValue = model.GetConstantValue(inv.ArgumentList.Arguments[1].Expression);
        if (!nameValue.HasValue || nameValue.Value is not String || ((String)nameValue.Value).Length == 0)
            return ImmutableArray.Create(Diagnostic.Create(AotDiagnosticDescriptors.NonLiteralMethod, inv.ArgumentList.Arguments[1].GetLocation()));

        // 控制器类型静态可知时，顺带检查流式返回值里的自定义值类型元素
        if (controllerType is INamedTypeSymbol controller)
            return DiagnoseStreamElements(inv, controller, (String)nameValue.Value);

        return ImmutableArray<Diagnostic>.Empty;
    }

    private static ImmutableArray<Diagnostic> DiagnoseStreamElements(InvocationExpressionSyntax inv, INamedTypeSymbol controller, String methodName)
    {
        var found = FindMethod(controller, methodName);
        if (found == null) return ImmutableArray<Diagnostic>.Empty;

        var element = GetStreamElementType(found.ReturnType);
        if (element == null) return ImmutableArray<Diagnostic>.Empty;
        if (!element.IsValueType || element.TypeKind == TypeKind.TypeParameter) return ImmutableArray<Diagnostic>.Empty;
        if (element.SpecialType != SpecialType.None) return ImmutableArray<Diagnostic>.Empty;

        var full = element.ToDisplayString();
        if (AotDiagnosticDescriptors.CommonStreamElements.Contains(full)) return ImmutableArray<Diagnostic>.Empty;

        return ImmutableArray.Create(Diagnostic.Create(
            AotDiagnosticDescriptors.CustomValueStream,
            inv.GetLocation(),
            $"{controller.Name}.{found.Name}",
            element.Name));
    }

    // 按名称查找方法（派生类优先，重写只取最派生的一个）；重载或缺失时返回 null
    private static IMethodSymbol? FindMethod(INamedTypeSymbol controller, String methodName)
    {
        IMethodSymbol? found = null;
        for (var current = controller; current != null && current.SpecialType != SpecialType.System_Object; current = current.BaseType)
        {
            foreach (var member in current.GetMembers(methodName))
            {
                if (member is not IMethodSymbol m) continue;
                if (m.MethodKind != MethodKind.Ordinary || m.IsImplicitlyDeclared || m.IsGenericMethod) continue;

                if (found != null)
                {
                    if (IsOverriddenBy([found], m)) continue;

                    return null;
                }

                found = m;
            }
        }

        return found;
    }

    // 泛型返回类型声明为 Object 的调用点诊断。实参为字典/IPacket/已标记 DTO 时不报告
    private static ImmutableArray<Diagnostic> DiagnoseObjectResult(GeneratorSyntaxContext context, CancellationToken token)
    {
        var inv = (InvocationExpressionSyntax)context.Node;
        var model = context.SemanticModel;
        if (model.GetSymbolInfo(inv, token).Symbol is not IMethodSymbol method) return ImmutableArray<Diagnostic>.Empty;
        if (method.TypeArguments.Length != 1) return ImmutableArray<Diagnostic>.Empty;
        if (method.TypeArguments[0].SpecialType != SpecialType.System_Object) return ImmutableArray<Diagnostic>.Empty;

        // 只看注册/调用相关的公共入口，避免在无关 API 上误报
        if (!IsInvocationEntry(method)) return ImmutableArray<Diagnostic>.Empty;

        // 无实参或实参可静态判定为字典/IPacket/数组时不受影响
        if (inv.ArgumentList.Arguments.Count > 0)
        {
            var argExpr = inv.ArgumentList.Arguments[0].Expression;
            var argType = model.GetTypeInfo(argExpr).Type;
            if (argType != null && IsAotSafeArgument(argType)) return ImmutableArray<Diagnostic>.Empty;

            // 第二个参数（args）存在时才是真正的载荷
            if (inv.ArgumentList.Arguments.Count > 1)
            {
                var payloadType = model.GetTypeInfo(inv.ArgumentList.Arguments[1].Expression).Type;
                if (payloadType != null && IsAotSafeArgument(payloadType)) return ImmutableArray<Diagnostic>.Empty;
            }
        }

        return ImmutableArray.Create(Diagnostic.Create(AotDiagnosticDescriptors.ObjectResult, inv.GetLocation(), method.Name));
    }

    // 调用入口：ApiClient/ClientBase 的 InvokeAsync/Invoke、IApiManager 注册等公共 API
    private static Boolean IsInvocationEntry(IMethodSymbol method)
    {
        if (method.Name is not ("InvokeAsync" or "Invoke" or "Command" or "InvokeOneWay")) return false;

        var ns = method.ContainingType?.ContainingNamespace?.ToDisplayString();
        return ns == HostNamespace;
    }

    // 实参可安全承载的形态：字典、健值集合、IPacket/IAccessor、数组、已带 [JsonSerializable] 的 DTO
    private static Boolean IsAotSafeArgument(ITypeSymbol type)
    {
        if (type is IArrayTypeSymbol) return true;
        if (type.TypeKind == TypeKind.Dynamic) return true;

        if (type is INamedTypeSymbol named)
        {
            // 字典/集合：反射无关的序列化路径
            foreach (var i in named.AllInterfaces)
            {
                if (i.Name is "IDictionary" or "IReadOnlyDictionary" && i.ContainingNamespace?.ToDisplayString() == "System.Collections.Generic")
                    return true;
            }
            if (named.Name is "Dictionary" or "IDictionary" or "SortedDictionary" or "KeyValuePair")
                return true;

            // 已标记 [JsonSerializable] 的 DTO 由 Core 源生成器落成员访问器表
            if (HasJsonSerializable(named)) return true;

            // IPacket/IAccessor 直通（二进制路径）
            if (named.Name is "IPacket" or "IAccessor") return true;
        }

        return false;
    }

    private const String JsonSerializableName = "System.Text.Json.Serialization.JsonSerializableAttribute";

    private static Boolean HasJsonSerializable(ITypeSymbol type)
    {
        for (var t = type; t != null; t = t.BaseType)
        {
            if (t.GetAttributes().Any(e => e.AttributeClass?.ToDisplayString() == JsonSerializableName)) return true;
        }

        return false;
    }

    // 汇总诊断通道结果
    private static void ReportDiagnostics(SourceProductionContext context, ImmutableArray<Diagnostic> items)
    {
        if (items.IsDefaultOrEmpty) return;

        foreach (var item in items)
        {
            if (item != null) context.ReportDiagnostic(item);
        }
    }
    #endregion

    #region 产出
    // 输出生成源码。仅 .NET 5+（含模块初始化器）且在可用语言版本下生成
    private static void Emit(SourceProductionContext context, Compilation compilation, ImmutableArray<String> items)
    {
        if (items.IsDefaultOrEmpty) return;

        var set = new SortedSet<String>(StringComparer.Ordinal);
        foreach (var item in items)
        {
            if (!String.IsNullOrEmpty(item)) set.Add(item);
        }
        if (set.Count == 0) return;

        var tree = compilation.SyntaxTrees.FirstOrDefault();
        if (tree?.Options is not CSharpParseOptions options) return;
        if (!options.PreprocessorSymbolNames.Contains("NET5_0_OR_GREATER")) return;

        var builder = new StringBuilder();
        builder.AppendLine("// <auto-generated/>");
        builder.AppendLine("#nullable enable");
        builder.AppendLine();
        builder.AppendLine("namespace NewLife.SourceGenerator.Generated");
        builder.AppendLine("{");
        builder.AppendLine("    /// <summary>源生成的 Api 动作静态表注册。NewLife.Remoting 源生成器自动生成，请勿修改</summary>");
        builder.AppendLine("    internal static class ApiActionRegistrar");
        builder.AppendLine("    {");
        builder.AppendLine("        [global::System.Runtime.CompilerServices.ModuleInitializer]");
        builder.AppendLine("        internal static void Initialize()");
        builder.AppendLine("        {");
        foreach (var line in set)
        {
            builder.Append("            ").AppendLine(line);
        }
        builder.AppendLine("        }");
        builder.AppendLine("    }");
        builder.AppendLine("}");

        context.AddSource("ApiActionRegistrar.g.cs", SourceText.From(builder.ToString(), Encoding.UTF8));
    }
    #endregion
}
