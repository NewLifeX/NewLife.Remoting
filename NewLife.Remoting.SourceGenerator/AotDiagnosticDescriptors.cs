using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace NewLife.SourceGenerator;

/// <summary>NativeAOT 兼容性诊断描述符。用于在编译期提示「JIT 可用、AOT 下会静默降级」的调用写法</summary>
/// <remarks>
/// 分析器只处理保留要求无法传导的 Object/Type 宽面入口，纯静态可判定的写法才报告；
/// 严重度默认 Info/Warning，不擅自升级为 error，用户可在自己项目里通过
/// <c>&lt;WarningsAsErrors&gt;NLREM0001&lt;/WarningsAsErrors&gt;</c> 自选阻断。
/// </remarks>
// 描述以全角句号结尾，旧版 Roslyn 发布追踪分析器只认半角标点，属误报
#pragma warning disable RS1033
internal static class AotDiagnosticDescriptors
{
    /// <summary>规则分类</summary>
    public const String Category = "NewLife.Remoting.Aot";

    /// <summary>NLREM0001：泛型返回类型声明为 Object 且实参不是字典/IPacket/DTO，AOT 下拿不到响应成员</summary>
    public static readonly DiagnosticDescriptor ObjectResult = new(
        id: "NLREM0001",
        title: "泛型返回类型为 Object",
        messageFormat: "调用 '{0}' 时泛型返回类型声明为 Object，NativeAOT 下返回的复杂对象成员可能被裁剪；请声明具体返回类型，或改用无泛型的字典/文本重载。",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "NativeAOT 与裁剪下，声明 Object 的结果只能拿到原样文本或已保留成员的对象；声明具体类型可让分析器传导保留要求；未声明时按原样文本处理。");

    /// <summary>NLREM0002：实例入口 Register(controller, method) 的方法名不是字符串字面量</summary>
    public static readonly DiagnosticDescriptor NonLiteralMethod = new(
        id: "NLREM0002",
        title: "单方法注册的方法名不是常量",
        messageFormat: "Register(controller, method) 的方法名参数不是字符串字面量，源生成器无法为此调用点生成强类型委托，NativeAOT 下目标方法可能被裁剪；请改用字符串字面量或泛型入口 Register<TService>()。",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "生成器需要编译期确定的控制器类型与方法名，才能静态引用目标方法。");

    /// <summary>NLREM0003：注册目标类型是运行期才确定的 Type 变量</summary>
    public static readonly DiagnosticDescriptor RuntimeTypeRegister = new(
        id: "NLREM0003",
        title: "注册目标类型在运行期才确定",
        messageFormat: "注册目标类型为运行期确定的 Type，NativeAOT 与裁剪下无法静态保留其动作方法；请改用泛型入口 Register<TService>() 或直接传控制器实例/typeof 常量。",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "宽面入口已用 RequiresUnreferencedCode 声明裁剪语义，该诊断在编译期定位到具体调用点。");

    /// <summary>NLREM0004：流式返回自定义值类型元素，且未落在内置闭集泵内</summary>
    public static readonly DiagnosticDescriptor CustomValueStream = new(
        id: "NLREM0004",
        title: "流式返回自定义值类型元素",
        messageFormat: "动作 '{0}' 返回 IAsyncEnumerable<{1}>，其中的自定义值类型元素在 NativeAOT 下需要源生成器为其预生成流式泵；请通过 Register<TService>() 注册以触发生成，或改用引用类型元素。",
        category: Category,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: "运行期泛型实例化（MakeGenericMethod）在 NativeAOT 下不可用，内置闭集之外的值类型元素只能靠编译期生成的泵承接；否则回退路径将不可用。");

    // 内置闭集中的值类型元素名（与 ApiActionTable.RegisterCommonStreamPumps 保持一致）
    public static readonly HashSet<String> CommonStreamElements =
    [
        "System.Boolean", "System.Byte", "System.SByte", "System.Char",
        "System.Int16", "System.UInt16", "System.Int32", "System.UInt32",
        "System.Int64", "System.UInt64", "System.Single", "System.Double",
        "System.Decimal", "System.DateTime", "System.DateTimeOffset",
        "System.TimeSpan", "System.Guid",
    ];
}
