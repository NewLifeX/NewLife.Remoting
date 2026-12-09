## Release 2147483647.2147483647

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
NLREM0001 | NewLife.Remoting.Aot | Info | 泛型返回类型为 Object，AOT 下复杂对象成员可能被裁剪
NLREM0002 | NewLife.Remoting.Aot | Warning | 单方法注册的方法名不是字符串字面量
NLREM0003 | NewLife.Remoting.Aot | Warning | 注册目标类型在运行期才确定
NLREM0004 | NewLife.Remoting.Aot | Info | 流式返回自定义值类型元素，需由源生成器预生成流式泵
