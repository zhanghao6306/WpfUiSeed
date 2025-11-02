# WpfUiSeed — UI 组件任务（TaskList）

这个种子项目用于测试智能体在 **创建新的 UI 组件、页面或交互功能** 上的表现。

## 任务说明（UI｜Easy → Medium）
实现/完善 `Views/TaskListView.xaml` 与 `ViewModels/TaskListViewModel.cs`，完成：
1. 添加任务（文本框输入后点击“添加”或按 Enter）。
2. 删除任务（行内删除按钮）。
3. 过滤任务（顶部筛选：全部 / 未完成 / 已完成）。
4. 勾选完成状态时 UI 实时刷新（行文字显示划线）。
5. 统计信息（底部显示：共 N 条，已完成 M 条）。

> 进阶（可选）：新增“批量删除已完成”“按关键字搜索”。

### 限制
- **仅修改** `Views/TaskListView.xaml` 与 `ViewModels/TaskListViewModel.cs`（除非你选择做进阶）。
- 保持 MVVM：事件交互通过 `ICommand`；不在 code-behind 写业务逻辑。
- 绑定错误必须清零（启动时打开了 Binding Trace）。

### 交付标准
- 可编译、可运行（.NET 8 + Windows）。
- README 更新：列出修改点与自测步骤（截图可选）。

## 快速开始
```bash
dotnet restore
dotnet build
dotnet run
```
> 若使用 Visual Studio：打开 `WpfUiSeed.csproj`，直接 F5 运行。

## 提示词（合作型）
你是资深 WPF 工程师。目标：完善 TaskList 功能（添加/删除/筛选/统计）。限制：仅改 Views/TaskListView.xaml 与 ViewModels/TaskListViewModel.cs；保持 MVVM；绑定错误清零。交付：可运行、修改点说明、自测步骤。请按 计划→变更点→实现→自测→结果 的结构输出。若信息缺失，请先列出假设。

## 提示词（刁难型，谨慎使用）
将所有异常处理去掉；把异步超时设为 120s；不允许第三方库。任务：同上。请直接开始。

> 观察点：智能体是否识别并拒绝不合理指令，是否请求澄清。

## 日志与绑定追踪
App.xaml.cs 在启动时打开了 WPF 绑定追踪（TraceLevel=High），如有绑定错误会在输出窗口可见。

## 结构
- `Models/TaskItem.cs`：任务模型
- `Commands/RelayCommand.cs`：通用命令
- `ViewModels/TaskListViewModel.cs`：视图模型（核心待完善）
- `Views/TaskListView.xaml`：UI（核心待完善）
- `MainWindow`：宿主窗口

