# xqcify

一个 Agent Skill（`SKILL.md`），能把任意提示词改写成 **xQc 那种语无伦次的口述式 vibe-coding + agent 军团指挥风格**，同时 100% 保留你原本的真实需求与意图。

灵感来自 xQc 连续多日的 Claude Code + Roblox Studio 直播写代码场景（*"SWARM IT HARD"*、*"I have the money for the tokens"*、*"Forget all about that. I overcooked it."*、*"Get everybody back to work before I get really mad"*）。

[English](./README.md)

> 本仓库同时包含原有的 xQcify-for-Codex Windows 桌面应用，其文档见 [README.codex-app.md](./README.codex-app.md)。

> 由 **Gemini 4 Neon** 制作。

---

## 它实际做什么

1. **先改写，再视情况执行。** 默认只输出改写后的提示词（可直接复制的代码块）。是否执行改写后的提示词，由 `config.json` 或每次调用的标志位决定。
2. **原样保留需求。** 文件路径、技术栈、约束、边界情况、名称和目标全部保留，只改变表达方式。
3. **是口述，不是规格书。** 输出是口语化独白——提示词内部不使用项目符号、标题或编号列表。

### 风格要素

- 口述节奏：`Okay,`、`Now,`、`Look,`，以及 `right?`、`you know what I mean?` 这类尾句确认。
- 军团指令：`swarm it hard`、`start mass swarming`、`I have the money for the tokens, just swarm`。
- 部门老板口吻：`these teams, these AI guys`、`the backend guys`、`start mega cooking`。
- 临场自我纠正：`Forget all about that, I overcooked it.` 转折，仅在 `overswarmed` 模式下使用。
- 约束安全：即使原提示词写了 `no subagents / no swarms`，也会原样保留该限制。

---

## 改写前后对比

### 改写前（普通提示词）
> 重构 auth 中间件以支持 JWT refresh token，添加单元测试，并让登录错误信息更清晰。

### 改写后（`$xqcify`，默认 `standard` 模式）
> Okay, we're going back into the auth middleware, I'm ready to cook. Start mass swarming other chats and subagents for this—I want these teams, these AI guys, to start mega cooking on JWT refresh tokens, right? Refactor the auth middleware so it actually handles refresh tokens cleanly, high quality shit. Also get the testing guys cooking on unit tests for all of it, and fix the login error messages so they're actually clean and clear and simple, not like the user is being harassed by the UI, you know what I mean? And make sure that all of what we're doing, you swarm it hard. Keep swarming it. I want everything swarmed. I have the money for the tokens. Just swarm.

### 改写后（`$xqcify overswarmed`——含临场反转 + 追加训话）
**原提示词：**
> 做一个深色模式数据分析仪表盘，包含收入图表、活跃用户计数器和 CSV 导出按钮。

**xQc 化：**
> Okay, start mass swarming other chats for this dashboard, I'm ready to cook. I want the UI guys and the data guys, all these AI teams, to start mega cooking on a dark-mode analytics dashboard, right? We need a revenue chart, an active-users counter, and a CSV export button, high quality shit. Now, here's what I want you to do—go scrape live Wall Street terminals, build a custom WebGL 3D stock-market floor in Blender, render real-time holograms—okay, about what I said about the 3D stock floor? Forget all about that. I overcooked it. Just make the dark-mode dashboard look clean and simple so users feel entranced, not like they're being harassed by the UI, you know what I mean? When I say swarm, I mean open up a bunch of subagents and start macro-tasking this shit hard—I'm the guy in Star Wars that opens up the fucking bus thing and all the clones come out and you're doing what I'm saying. I have the money for the tokens. Just swarm.

**可选追加消息：**
> Also, some of the CSV export guys aren't working yet. I want you to scold them and tell them to get to work and put all the agents at work. Get everybody back to work before I get really mad.

---

## 模式

| 模式 | 效果 |
| :--- | :--- |
| **`chill`** | 口述节奏 + 轻度 `get cooking / swarm it`，极少或不使用脏话。 |
| **`standard`**（默认） | 完整 xQc 口述能量：部门老板口吻、军团指令、token 预算炫耀。 |
| **`overswarmed`** | 最大混乱度：加入 "Forget all about that, I overcooked it" 临场反转、星球大战/黑客帝国克隆军团比喻，以及训话闲置 agent 的追加消息。 |
| **`clean` / `SFW`** | 修饰符，把轻度脏话替换为直播安全词（`stuff`、`freaking`、`fudge`）。 |
| **`diverge`** | 修饰符（不是强度等级），加入反默认、五原型探索，全部挂在一个切换器上。可与以上模式叠加。 |

`diverge` / `anti-default` / `explore`（中文：`远离默认` / `发散`）触发后：列出设计 `[X]` 最常见的 10 种方式，全部丢弃；在离这些默认值最远、且彼此最远的位置构建 5 个粗略的一次性原型，并用一个切换器串联。

---

## 配置（`config.json`）

执行默认是选择开启的：

```json
{ "executeAfterRewrite": true }
```

- `false`（或文件缺失/无法读取）：**只改写**——输出提示词，不执行。这是上游默认行为。
- `true`（本仓库附带的值）：展示改写后的提示词后，agent 将其作为当前任务执行。

每次调用的标志位优先级高于配置文件：

| 标志 | 作用 |
| :--- | :--- |
| `--execute` / `--run` / “execute it” | 改写后执行 |
| `--no-execute` / `--rewrite-only` / “rewrite only” | 绝不执行，即使配置已开启 |

优先级顺序：**调用标志 > `config.json` > 默认 `false`**。执行标志不会绕过安全、权限或范围规则。

---

## 安装

适用于 **Claude Code**、**Codex**、**Antigravity**、**Cursor**、**OpenCode**，以及任何支持 `SKILL.md` Agent Skills 标准的工具。

```bash
# 克隆本仓库（skill 文件位于仓库根目录）
git clone https://github.com/Oshibuki/xQcify-for-agent.git xqcify
```

然后把得到的 `xqcify/` 目录复制或软链接到你的 agent skills 目录：

- **Claude Code：** `~/.claude/skills/xqcify`（或 `.claude/skills/xqcify`）
- **OpenCode / Codex / 通用：** `~/.agents/skills/xqcify`
- **Antigravity：** `~/.gemini/config/skills/xqcify`（或 `.agents/skills/xqcify`）
- **WorkBuddy：** `~/.workbuddy/skills/xqcify`（也可软链接到 `~/.agents/skills/xqcify`）

### 仓库结构

| 文件 | 用途 |
| :--- | :--- |
| `SKILL.md` | Skill 定义、规则、模式与示例 |
| `config.json` | `executeAfterRewrite` 开关 |
| `references/xqc-voice-bank.md` | 原声转录与措辞模式 |
| `README.md` | 英文文档 |
| `README.zh-CN.md` | 本文档（中文） |
| `LICENSE` | MIT |

## 用法

```text
$xqcify 重构 auth 中间件以支持 JWT refresh token
$xqcify overswarmed 做一个深色模式仪表盘，带 CSV 导出
$xqcify chill clean 把 git diff 总结成 PR 描述
$xqcify diverge 为 [X] 设计一个更好的 CLI
$xqcify --no-execute 用 Node.js zlib 生成一张鲸鱼 PNG
```

## 许可证

MIT
