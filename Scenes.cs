using System;
using System.Text.RegularExpressions;

// Multi-slot scene bank: each domain supplies department framing, entity-bound setups,
// vivid reactions, punchy analogies, and bilingual callbacks using '$' for the extracted target.
static partial class FullRewrite {
    sealed class Scene {
        public string deptCn,deptEn;
        public Regex cue;
        public string[] setups,reactions,analogies,callbacks,reactionsEn,callbacksEn;
        public Scene(string dc,string de,string pattern,string st,string rc,string an,string cb,string rcEn,string cbEn){
            deptCn=dc;deptEn=de;
            cue=new Regex(pattern,RegexOptions.IgnoreCase);
            setups=st.Split('|');
            reactions=rc.Split('|');
            analogies=an.Split('|');
            callbacks=cb.Split('|');
            reactionsEn=rcEn.Split('|');
            callbacksEn=cbEn.Split('|');
        }
    }

    static readonly Scene[] scenes={
        new Scene(
            "行程规划组","the itinerary squad",
            @"旅游|行程|游玩|旅行|几日游|酒店|景点|自由行|路线规划|itinerary|travel|trip|hotel|vacation",
            "就看「$」这条线，|你把「$」摊到地图上看看，|聊到「$」这事儿，",
            "我最怕「$」在地图上几个点贴得挺近，真走起来下个坡、过座桥、再爬回刚才那个高度，bro，等我到地方人家在收摊了。|我一看「$」排得跟早高峰地铁表一样满就想问一句，chat，我是去玩的还是替快递公司跑最后一公里的？|「$」如果每一站都卡着分钟算，路边看见个好玩的我都得忍着走，那还不如在家看攻略视频呢，bro。",
            "纸上画圈谁不会，真背着包走起来，腿可是会投票的。|别把度假安排成特种兵拉练，给「$」留点喘气的缝儿。",
            "咱把自己放进「$」那条路上想想，从上一站出来，下一站到底顺不顺路？|「$」排在纸上多漂亮都行，真到了那儿，我是想看风景还是全程盯着表？|把「$」走一遍，要是自己都不想第二天六点爬起来，那就得调。",
            "If $ looks like a delivery driver's shift schedule instead of a trip, bro, I'm already tired just reading it.|Picture me following $ on the map: everything looks two inches apart until I'm climbing stairs for twenty minutes while the place closes.|With $, give me breathing room—if I have to sprint between stops like a speedrun, chat, what are we even doing?",
            "Put yourself actually walking $—does the next stop flow naturally, or am I fighting the clock all day?|For $, I want the day to feel good in real life, not just packed on paper."
        ),
        new Scene(
            "表单交互组","the auth and forms crew",
            @"表单|验证码|登录失败|注册失败|登录页|登录框|登录表单|注册表单|提交表单|login form|signup|sign in|captcha|form",
            "就说「$」这一关，|盯着「$」这块看，|一说到「$」，",
            "我把「$」那一长串全填完了，按一下，等会儿，到底进去了没有？要是我还得倒回去猜哪一格红了，我都想把键盘递给它自己填。|想象一下，「$」就差最后一步了，啪，它把我前面填的清空让我从第一格重来。Bro，我是在给它做打字训练吗？|用户在「$」这儿卡三次，第四次肯定直接关页面走人了，谁有耐心跟输入框玩猜谜啊，chat。",
            "进门第一道槛就把人绊一跤，屋里装修再豪华也没人看得见。|「$」这种入口活儿，就该像刷门禁一样滴一声直接过。",
            "我关心的就是从我动手填「$」到真能进去，中间到底要折腾几回。|你把自己换成第一次碰「$」的人想想，哪一格最容易让人血压上来？|「$」顺了，后面一整套流程才算真正立起来。",
            "Imagine filling out all of $, hitting submit, and it just wipes the whole thing and sends me back to box one. Bro, am I doing typing practice here?|With $, the second I hit submit I need to know instantly if it worked or which exact field tripped it—no guessing games, dud.|If $ fights the user at the front door, nobody's sticking around to see the rest of the app.",
            "Trace $ from first keystroke to logged-in state—where's the exact spot a fresh user gets stuck?|For $, zero mystery, instant feedback, straight through the door."
        ),
        new Scene(
            "存储持久化组","the persistence guys",
            @"存档|备份|丢失|恢复文件|保存失败|数据丢|persistence|save file|backup|data loss|autosave",
            "碰到「$」这种事，|一提「$」我就紧张，|盯紧「$」这条线，",
            "我对「$」点了保存，关掉，再打开，欸，刚才那一大段去哪儿了？哪怕只丢一次，下次我都得先复制三遍才敢关窗口。|最吓人的是「$」左边说存好了，右边说我这儿没收到。兄弟，你俩先统一一下口径，我那份东西到底在哪儿？|别的 bug 顶多让我骂两句，「$」要是把用户心血吞了，那是直接让人当场卸载的级别，bro。",
            "这就像把钱包交给你保管，回头你一脸无辜地问我今天带没带钱。|「$」是底线活儿，宁可慢半拍写实，也不能假装存上了。",
            "就「$」这块，我下次关掉再打开，敢不敢百分百相信刚才那个结果还在？|我看重的是「$」用完关掉、再回来还能严丝合缝接得上。|把「$」的写入和回读对一遍，别留任何嘴上说存了其实没落盘的坑。",
            "I hit save on $, close it, come back, and it's gone? Bro, even one time and I'm copying everything to Notepad for the rest of my life.|The scariest thing with $ is the UI saying saved while storage says nothing ever landed. Get both sides on the same page, dud.|You can forgive a visual glitch, you never forgive $ eating somebody's work.",
            "For $, if I close the window and reopen it right now, can I actually trust what's there?|Verify the full write-and-reload round trip on $, no fake green checkmarks."
        ),
        new Scene(
            "文案引擎组","the prompt and copy crew",
            @"模板化|套话|废话|口头禅|改写|提示词|说话风格|语音输入|机器味|人机味|template|boilerplate|rewrite|prompt|tone|robotic",
            "咱拿「$」照照镜子，|就「$」这毛病，|说到「$」，",
            "碰到「$」这种活儿，最怕你让它改个按钮它聊半天麦克风，把按钮换成一台拖拉机它还在聊那个麦克风。Bro，我打的字到底去哪了？|要是把「$」里头那几个名词拿手一挡，剩下的话可以原封不动贴给隔壁卖披萨的，那不就是纯套壳吗，chat？|聊到「$」，我最怕那种连点三下出来的全是一个模子刻的，换汤不换药，一眼就看出是死板脚本在复读。",
            "真正对味的「$」得像真人盯着屏幕在骂街，指哪打哪，绝不背稿子。|把死板的罐头句子全扔了，让「$」每一句都咬住原话里的真东西。",
            "就说「$」吧，我想听两句就能反推出原本到底在干什么活儿。|我要的是冲着「$」来的那股活人劲儿，连吐槽都得指着具体东西说。|让「$」每次换一版都真换思路，而不是只换开头那两个词。",
            "Picture $ giving me the exact same canned intro whether I'm fixing a button or launching a rocket. Bro, did it even read what I typed?|If I cover the nouns in $ and the rest could be pasted onto a pizza order, dud, that's pure template slop.|With $, every single line needs to lock onto the real task instead of recycling the same three catchphrases.",
            "Read $ back out loud—can you immediately tell what specific job I'm talking about?|For $, make every roll feel like a real person reacting to this exact input, not a soundboard."
        ),
        new Scene(
            "浮窗定位组","the overlay positioning crew",
            @"(?:按钮|图标|控件|浮窗|面板)[^_（）(){}]{0,12}(?:消失|跑|飘|偏移|不见|点不到|跳|错位)|(?:消失|跑掉)[^_（）(){}]{0,8}按钮|button.{0,12}(?:disappear|jump|shift|missing|offset)|overlay.{0,12}(?:drift|off|misalign)",
            "盯着「$」的坐标看，|就「$」这走位，|讲真，「$」这块，",
            "我鼠标刚移到「$」上面，欸，人呢？我把手一松它又回来了。Bro，我点的是控件还是在玩打地鼠？|鼠标在这儿，「$」也在这儿，手指一落下去目标没了。等一下，这玩意儿还会读我的输入提前闪避啊？|窗口稍微一缩放，「$」就自己漂移到天边去了，chat，我是来干活的不是来满屏幕抓宠物的。",
            "它得钉死在那个位置上，像焊在工具栏里一样纹丝不动。|「$」要是连让人稳稳点中都做不到，里面写得再花也没用。",
            "我眼睛都已经找到「$」了，总不能还得预判它下一秒的走位吧？|就我按下去的那一瞬间，「$」那个坐标到底是谁给改偏了？|把「$」的边界和重绘时机锁死，点下去就得稳稳命中。",
            "I move my mouse right onto $, click, and boom—it teleports out of the way. Bro, is this a UI control or a boss fight?|With $, I resize the window two pixels and suddenly it's floating off in Narnia, chat.|I should not have to predict the movement pattern of $ just to land a click.",
            "Nail down the exact bounds and reflow for $ so it stays glued where my eyes already are.|When my finger drops on $, it needs to be right there—zero dodge frames."
        ),
        new Scene(
            "性能优化组","the performance squad",
            @"加载|启动速度|启动慢|首屏|响应时间|打开[^_（）(){}]{0,8}慢|等待时间|耗时|延迟|太慢|运行速度|响应速度|下载速度|提速|load|loading|startup|slow|latency|speed|ttfb|first paint",
            "就「$」这个耗时，|盯紧「$」这几秒，|说回「$」的速度，",
            "就「$」这块，我点一下，等，等，等，开始怀疑刚才是不是没点上。好，我再点一下，两个一起弹出来了。兄弟，这个时间差能把人整疯。|想象一下，一碰到「$」，我转头看了眼 chat，又转回来，那个圈还在转。绝了，整个页面就那个加载圈跑得最流畅。|我鼠标都已经移到下一步要点的地方了，「$」那边还在慢悠悠热身。等会儿，我现在是在跟自己的电脑玩回合制吗？",
            "手都已经在下一拍上了，画面慢半拍就像打节奏游戏延迟 500 毫秒。|把「$」卡脖子的那一段揪出来，别让我每次打开都像在等烧水。",
            "我说的「$」，就是从我按下去到真能接着干活，中间卡死人的那一截。|你就想想那种手顺势往下走、「$」啪一下正好接上的感觉，bang，就那一下。|把「$」最耗时的瓶颈干掉，别拿微不足道的边角优化交差。",
            "I click $, wait, start doubting my own click, click again, and boom—both fire at once. Bro, that tiny dead gap is brutal.|Picture clicking $, looking away at chat, looking back, and the spinner is still doing laps. Cool, the spinner runs at 240fps while $ is asleep.|My hand is already moving to the next action while $ is still warming up—are we playing turn-based desktop apps now?",
            "What I care about in $ is the dead time between my click and being able to actually work.|Find the real bottleneck blocking $ and cut the wait so it snaps right into place."
        ),
        new Scene(
            "动效手感组","the motion and polish crew",
            @"按钮[^_（）(){}]{0,6}(?:动效|动画)|动效|过渡动画|动画|缓动|转场|丝滑|animation|transition|easing|motion|keyframe|micro-interaction",
            "盯紧「$」这一下动效，|就拿「$」的曲线说，|看「$」动起来这半秒，",
            "我点下去，「$」缩一下，弹回来，bang，手指和画面刚好踩在一个拍子上。你要是慢半拍，我都开始怀疑刚才是谁点的了。|你看「$」的起、走、停，前面都挺顺，最后突然啪一下硬切到终点，像有人把视频剪断了一样难受。|随便想个好抽屉，拉出来快到头轻轻收一下；「$」要是一路匀速咣一下撞墙，bro，光看我都替它疼。",
            "好的「$」不是演电影，是让手指觉得按下去有回弹、有分量。|要是我都去点下一个按钮了，「$」还在表演上一轮谢幕，bro，观众早走了。",
            "我盯着「$」，最在意的其实就是它从起手到停稳那零点几秒的收尾。|「$」那一下曲线要是调对了，我能坐这儿来回点半天，absolute cinema。|别把「$」拖成慢动作回放，干脆、跟手、收得住。",
            "I press down and $ should dip and snap right back on the exact beat of my finger—if it trails half a second behind, dud, it feels like mud.|Watch $ from start to stop: smooth, smooth, and then bang—it slams into the end state like someone cut the clip.|With $, if I'm already clicking the next control while the last animation is still doing its curtain call, wrap it up, bro.",
            "The magic in $ is that tiny ease-in and settle right as my finger lifts off the mouse.|Nail the timing curve on $ so it feels snappy enough I want to click it ten times in a row."
        ),
        new Scene(
            "交互体验组","the interaction crew",
            @"按钮|快捷键|鼠标|交互|拖拽|悬浮|热键|点击|button|shortcut|hotkey|click|drag|hover|interaction|focus",
            "就「$」这个交互动作，|说到「$」的手感，|把手放上去试「$」，",
            "我手指按在「$」上就想知道一件事：吃到这一下输入没有？要是我还得停下来盯着屏幕猜，手就已经忍不住再按一次了。|我把鼠标挪到「$」点一下，视线早就往下走了，要是还得把视线拉回来确认它响没响应，bro，节奏全断了。|最烦的是「$」点快一点就吞输入或者乱抢焦点，chat，工具是来顺着我手走的，不是来给我设障碍赛的。",
            "顺手的「$」用两次就能肌肉记忆，难用的每次都要停下来读说明书。|让「$」的反馈干脆利落，按下去就有回音，别装听不见。",
            "就「$」这块，我想要的是用两次以后手自己就知道往哪儿走的顺滑感。|我最怕一顿操作下来，我和「$」对刚才到底点了几次各有各的理解。|把「$」的触发、焦点和回馈全捋顺，别吞键也别误触。",
            "The millisecond my finger hits $, I want to know it registered—if I have to squint and guess, I'm already double-clicking it by accident.|I hit $ and my eyes are already moving on; forcing me to look back and verify if it worked breaks the entire flow, bro.|Nothing tilts me faster than $ eating inputs or stealing focus mid-typing.",
            "For $, I want instant muscle-memory clarity—zero guessing whether the input landed.|Tighten up focus, feedback, and responsiveness on $ so it never fights the user's hands."
        ),
        new Scene(
            "引擎性能组","the frame-time and perf crew",
            @"掉帧|帧率|卡顿|卡死|卡爆|卡成|很卡|性能|内存|CPU|GPU|FPS|stutter|frame drop|lag|freeze|memory leak|cpu|gpu|fps|jank",
            "盯着「$」的帧时间看，|一说到「$」掉帧，|就「$」这个性能表现，",
            "平时看着飞快，偏偏我一动手操作，「$」啪地卡一拍。你拿平均帧率给我看，数字漂亮得要死，那一下卡顿我可是亲眼看见了，chat。|我手一路滑过去，「$」要是给我切成昨天、今天、明天三张幻灯片，bro，那我直接打开相册翻图算了。|「$」空跑的时候像超跑，真上了真实数据就开始喘气，就像热身区破纪录、一上跑道蹲下系鞋带的家伙。",
            "平均数会骗人，1% Low 掉那一下才是真正把人从沉浸里踢出来的罪魁祸首。|把「$」里偷偷吃内存和卡主线程的那块揪出来，别拿表面数据糊弄。",
            "我就想知道，真到了我使劲压榨它的那一刻，「$」这块撑不撑得住？|我说的就是「$」那一下突卡，顺的时候你注意不到，卡一次整个人瞬间出戏。|别只看空载跑分，把「$」高负载下的尖刺削平才是真本事。",
            "It runs smooth when I'm doing nothing, then the second I actually touch $, bang—a massive hitch. Don't wave average FPS at me, chat, I saw that freeze with my own eyes.|If dragging through $ turns into a three-slide PowerPoint presentation, bro, I'll just open a photo viewer.|Watching $ crush an empty screen and choke on real load is like breaking world records in warmups then tying your shoes on the track.",
            "I want to know whether $ holds up under real heavy use, not an empty test bench.|Hunt down the spike behind $—smoothness is invisible, one stutter ruins everything."
        ),
        new Scene(
            "网络通信组","the netcode and socket crew",
            @"断开|断连|掉线|重连|WebSocket|网络超时|连接超时|心跳|websocket|disconnect|timeout|reconnect|socket|heartbeat|network",
            "盯住「$」这条连接，|就「$」老断这事，|说到「$」的链路，",
            "想象一下两边聊得好好的，「$」突然没声了。我这边以为你还在听，你那边早就下班了，那个在线绿点还特别自信地亮着。|最搞的是「$」两头都一脸无辜：这边说我发了，那边说我没收到。Okay，那中间这条线刚才去摸鱼了吗，bro？|「$」连上了却不保活、断了也不干脆重连，留个半死不活的僵尸状态挂在那儿，chat，谁顶得住啊。",
            "这就像打电话对面已经挂了，我还在对着忙音激情输出三分钟。|把「$」的心跳、超时和重连状态机摊开看，到底谁先撒的手。",
            "就盯着「$」最后一次还好好的，跟第一次出问题之间，到底差了哪一个包。|「$」这条连接到底是什么时候开始装死的，bro？|把「$」的断线原因和重连兜底讲透，别留幽灵连接。",
            "Picture both sides talking fine and then $ just ghosts out—my end thinks we're live, the green dot is smiling at me, and the server checked out a minute ago.|The funniest part of $ is both ends acting innocent: client says I sent it, server says I never got it. Bro, where did the packet go, vacation?|Leaving $ in a zombie half-open state is way worse than failing loud and reconnecting clean.",
            "Pinpoint the exact gap between the last healthy heartbeat and the first failure on $.|When did $ actually die, and who dropped the connection first?"
        ),
        new Scene(
            "QA 排查组","the debugging squad",
            @"报错|异常|崩溃|闪退|白屏|黑屏|失败|bug\b|故障|修复|排查|crash|error|exception|blank screen|white screen|debug|fix|broken",
            "先把「$」的现场定格，|就「$」这个故障，|查「$」的时候别急，",
            "你想象我按刚才那个顺序走一遍，「$」砰地又崩了；换个顺序，欸，好了。你现在告诉我修好了？我手都还停在原地呢，bro。|我最怕「$」那种我一喊人来看它就装乖，人刚转头，bang，又炸了。这 bug 还知道挑观众出场是吧？|屏幕上最后弹出来那行报错，就跟案发现场最后跑出来的路人一样，查「$」先别急着给他戴手铐，前面到底谁踹的第一脚？",
            "拿个 try-catch 把报错捂住不叫修好「$」，那叫把烟雾报警器电池抠了。|追根溯源顺着调用链往上摸，把「$」的真凶拎出来。",
            "我在意的是「$」这件事，最早从哪一步开始走歪的。|我倒想看看，把「$」完全一样的操作再来一遍，它还有没有刚才那个脾气。|根因讲清楚、复现路径对得上，「$」才算真正过关。",
            "Picture me doing the exact same steps and $ blows up, then I call someone over to look and suddenly it behaves. Bro, does this bug have stage fright?|The final error message on $ is just the last guy running out of the building—don't handcuff him yet, find who kicked the first domino.|Slapping a band-aid over $ without finding the root cause is like pulling the batteries out of a smoke detector.",
            "Show me the very first step where $ goes sideways, not just the last symptom.|Make sure the exact repro for $ stays dead after the fix."
        ),
        new Scene(
            "视觉配色组","the color and theme crew",
            @"配色|颜色|色调|对比度|深色模式|夜间模式|主题色|palette|color|contrast|dark mode|light mode|theme",
            "把「$」往远了退两步看，|就「$」这套色彩，|盯着「$」的层次看，",
            "你把「$」里那几块颜色单拎出来一块块看，欸，都挺好看；啪，全摆一块，怎么每块都在抢着当主角啊？|我眯起眼睛往屏幕上一扫，「$」里第一眼亮起来的要是某个无关紧要的小角落，bro，那家伙凭什么拿全场最佳？|尤其是做「$」，字灰得跟背景融成一团，读两行我就得把脸贴到显示器上，chat，别考验我视力啊。",
            "配色不是往画布上倒彩虹，是靠主次和对比度把视线牵着走。|让「$」该亮的地方亮、该退的地方退，一眼分出老大老二。",
            "这套「$」摆在一起，眼睛到底先落在哪儿，对比度够不够，一眼就见分晓。|我说的就是那种扫一眼「$」，重点自己跳出来、背景乖乖托底的感觉。|别让「$」花里胡哨抢戏，干净、耐看、层次分明。",
            "Pull every color in $ out by itself and it looks fine; put them all together and suddenly every box is screaming for main-character energy.|Squint at $ for one second—if some random corner pops brighter than the primary action, bro, who gave that corner MVP?|With $, if the text melts into the background and I'm leaning into my monitor like a referee, contrast is cooked.",
            "Look at $ as a whole: where does the eye land first, and is the hierarchy unmistakable?|Dial in $ so the important stuff pops naturally and the rest steps back."
        ),
        new Scene(
            "UI 布局组","the frontend UI guys",
            @"布局|排版|弹窗|首页|界面|页面|仪表盘|菜单|侧边栏|工具栏|网站|\bUI\b|layout|dashboard|modal|sidebar|toolbar|navbar|homepage|interface|page",
            "把「$」当成第一次打开看，|就「$」这个版面，|盯着「$」的布局，",
            "我一打开「$」，左边在叫我看它，右边也在叫我看它，中间那个我真想用的功能反而像来旁听的。Chat，谁才是主角？|想象我第一次进「$」，连说明都没看，眼睛先落在哪儿、手下一秒会往哪儿去？对，我就盯着这俩动作。|把「$」稍微缩窄一点看，要是每一块都在举手抢答、挤成沙丁鱼罐头，我根本不知道先听谁的，you know what I mean？",
            "好界面像整理干净的工作台，顺手就能摸到工具；乱界面像把一抽屉东西全倒桌上。|给「$」做减法、立主次，别把所有按钮都堆成飞机驾驶舱。",
            "我看「$」最直观的标准就是，眼睛能不能顺着一条线一路扫下去不打架。|我就想进「$」一眼看到要找的东西，找到了直接动手，boom。|把「$」的空间呼吸感和视觉动线理顺，别让用户到处找入口。",
            "I open $ and the left panel is yelling at me, the right panel is yelling at me, and the thing I actually came to use is sitting in the back row. Chat, who's the main character?|Picture a brand-new user landing on $ without reading a manual: where do their eyes go first, and where does the mouse move next?|Zoom out on $—if every widget is raising its hand at the same time, nobody knows what to click first, dud.",
            "For $, my eyes should glide straight to the primary action with zero clutter fighting for attention.|Make $ feel clean, intentional, and obvious on the very first glance."
        ),
        new Scene(
            "物理手感组","the physics and feel guys",
            @"赛车|物理|悬挂|轮胎|漂移|碰撞|重力|手感|驾驶|刹车|physics|suspension|tire|drift|collision|gravity|handling|driving|car",
            "就「$」这一下物理反馈，|上手试「$」的时候，|盯着「$」的重心转移，",
            "我手一松，「$」要是瞬间停得跟被人拔了电一样，我就会想，等下，它刚才那一身惯性和重量去哪儿了？|你想象一下冲出去、猛地一拐，「$」整个重量往外侧甩出去，欸，再稳稳收回来。就这么一甩一收，隔着屏幕都能感到分量。|要是「$」开起来像块肥皂在瓷砖上滑，或者碰一下像两块纸板撞一起，bro，灵魂直接少了一半。",
            "玩家不一定懂公式，但手一碰「$」三秒钟就能分出是真重量还是塑料壳。|把「$」的惯性、阻尼和碰撞反馈调实，别飘得像在月球上。",
            "我就想知道，光靠看「$」怎么动，能不能猜到刚刚那一下使了多大劲？|「$」这东西我手一碰就知道对不对，真就差那么一点点重量感。|调出「$」的真实抓地和回弹，别让手感发飘。",
            "I let off the input and $ stops dead like somebody yanked the power cord—bro, where did all the momentum go?|Picture whipping $ hard into a turn, feeling the weight shift across, and then catching it cleanly on exit—that's the juice.|If $ glides like a bar of soap on wet tile or bounces like cardboard, dud, the whole feel collapses.",
            "You should be able to feel the weight and force inside $ just by watching it move.|Tune $ until the momentum, grip, and feedback click the second your hands touch it."
        ),
        new Scene(
            "镜头运镜组","the camera guys",
            @"镜头|视角|运镜|相机|camera|viewport|fov|pan|zoom|framing",
            "就「$」这个镜头，|盯着「$」的视角，|说到「$」的跟随，",
            "我眼睛正死死跟着目标走，「$」忽然对旁边那堵墙产生了浓厚兴趣，咔嚓把我视野挡严实了。Bro，那堵墙拿了多少出场费？|想象坐副驾，车拐弯你会顺着往那边看对吧？「$」要是像有人按着你脑袋突然硬拧过去，沉浸感瞬间清零。|「$」晃得太厉害像手持地震仪，锁得太死又像监控探头，中间那个顺滑跟随才最见功力，chat。",
            "最好的「$」是让你一直看得清想看的东西，甚至忘了它的存在。|把「$」的阻尼、穿墙避让和视线引导调顺，别跟玩家眼睛对着干。",
            "我说的「$」，最妙的就是一直把焦点稳稳托在视野里，一点不抢戏。|眼睛想往哪儿走，「$」就刚好提前半拍接住，absolute cinema。|检查「$」在拐角和高速移动时的表现，绝不穿模、绝不晕人。",
            "My eyes are locked on the action and suddenly $ decides that random brick wall is the star of the show. Bro, how much did that wall pay for screen time?|Good $ feels like turning your head naturally in a car; bad $ feels like somebody grabbing your neck and yanking it.|If $ jitters on collisions or whips around too hard, chat, I'm getting motion sick in ten seconds.",
            "The best $ keeps what I care about framed so smoothly I forget a camera even exists.|Keep $ steady, smart around walls, and always one beat ahead of where I want to look."
        ),
        new Scene(
            "玩法关卡组","the gameplay and level design guys",
            @"地图|关卡|地形|游戏|玩法|玩家|怪物|角色|战斗|生物群系|群系|树冠|biome|level|map|gameplay|player|enemy|combat|boss|quest|canopy",
            "把人直接扔进「$」里看，|就「$」这个玩法循环，|说到「$」的体验，",
            "你把我丢进「$」，给我十秒钟，我第一反应是兴奋地往前冲，还是站在原地问 chat 我现在该干嘛？这俩差距可太大了。|我最爱「$」那种我都准备关游戏了，突然余光扫到个东西，欸，那边是什么？等反应过来又多玩半小时，那才叫 cook 到了。|要是「$」打两下就重复得像上班打卡，或者满地图空荡荡像刚建好的毛坯房，bro，玩家三分钟就切台了。",
            "核心循环立不住，堆再多特效也只是精装空壳；节奏一上头，方块人都能玩通宵。|给「$」做出钩子、反馈和层次，让玩家手比脑子先动起来。",
            "就「$」这一块，换成你自己上手玩十分钟，你会不会忍不住想再来一把？|我要的是玩家在「$」里嘴上说着最后一次，手已经又点开了下一局。|把「$」的引导、节奏和爽点打磨透，别留空档期。",
            "Drop me into $ for ten seconds: am I immediately hooked and pushing forward, or standing around asking chat what I'm supposed to do?|The best part of $ is when I'm about to log off, spot one more thing out of the corner of my eye, and suddenly it's an hour later—that's mega cooking.|If $ feels like an empty blockout or repetitive busywork after two minutes, bro, players are alt-F4ing.",
            "Playtest $ yourself—does it actually give you that one-more-run itch?|Nail the loop, pacing, and payoff in $ so players' hands move before they even think."
        ),
        new Scene(
            "音频音效组","the audio and sound crew",
            @"音效|音乐|声音|语音(?!输入)|音量|耳机|音频|bgm|audio|sound|sfx|music|volume|mix",
            "闭上眼单听「$」，|就「$」这一下声音，|说到「$」的听感，",
            "我把眼睛一闭，光听「$」能不能猜到刚才发生了什么？同样咔哒一下，调得好的像真机关，敷衍的像有人在旁边敲塑料杯。|第一次听「$」，欸，挺酷；想象一下它在你耳机里连着播五十遍，bro，到底是我在用它还是它在对我实施声波攻击？|要是「$」平时听不见、突然某个音效炸得震耳膜，chat，我耳机差点飞出去。",
            "好声音是给画面加倍的隐形特效，刺耳和失衡的声音三秒就能劝退。|把「$」的响度、层次和触发频率控制好，耐听比响更重要。",
            "我说的「$」，你放回真实场景里配着画面听，对不对味一秒就出来了。|「$」跟画面严丝合缝卡在同一拍上的那一下，真的特别上头。|调平「$」的音量和听觉疲劳度，戴着耳机久听也得舒服。",
            "Close your eyes and just listen to $—can you tell what happened instantly, or does it sound like someone tapping a plastic cup?|Hearing $ once is cool; now imagine it firing fifty times straight into your headphones. Bro, is this feedback or torture?|If $ spikes out of nowhere and blows out my ears after being whisper-quiet, chat, fix that mix.",
            "Drop $ back into the live scene and check if it lands on the exact same beat as the visuals.|Keep $ punchy, balanced, and clean enough that it still feels good on the fiftieth play."
        ),
        new Scene(
            "数据报表组","the data and analytics crew",
            @"表格|数据|统计|Excel|报表|图表|销量|销售额|趋势|预算|指标|table|chart|report|analytics|metrics|csv|excel|spreadsheet|revenue",
            "把「$」摆到桌面上一扫，|盯着「$」这堆数字，|看「$」这张表，",
            "我看着「$」一长串数字，眼睛从上滑到下又从下滑到上，最后还得拿手指着屏幕才能对齐行号。兄弟，我是在看结论还是玩找不同？|「$」里两个数突然差出一大截，我第一反应就是哪一块变了？要是还得我自己翻三页对口径，那这报表等于没帮上忙。|别把「$」做成密密麻麻一堵数字墙，chat，领导和我都不是人肉 OCR，先告诉我重点在哪儿。",
            "数据本身不会说话，排对了层次和对比，异常和趋势自己就会跳出来。|让「$」一眼看懂结论，再点下去每一笔明细也都经得起核对。",
            "就「$」这部分，最有价值的是那几个数字放一块到底说明了什么。|我想要「$」那种三秒看出差异、往下挖细节又严丝合缝的感觉。|把「$」的口径、重点和异常值拎清，别让我自己拿计算器验。",
            "I'm scanning $ up and down, dragging my finger across the screen just to line up a row. Bro, am I reading insights or playing spot-the-difference?|When two numbers in $ jump apart, my first question is what moved—if I have to dig through three tabs to figure it out, the report missed the point.|Don't hand me a wall of raw cells for $, chat; surface the signal first and keep the math airtight underneath.",
            "For $, show me what the numbers actually mean at a glance, then let the details back it up.|Make the trends, deltas, and outliers in $ jump right off the page."
        ),
        new Scene(
            "搜索检索组","the search and filtering crew",
            @"搜索|筛选|查找|排序|过滤|检索|search|filter|sort|query|lookup|index",
            "拿「$」实际搜一次看，|就「$」这个检索，|说到「$」找东西，",
            "我明明知道东西就在里面，名字我都快背出来了，用「$」搜完还得自己一行行往下翻。Bro，最后怎么变成我在给电脑干活？|想象我打完关键字手都放回车上了，「$」吐出来一大堆勉强沾边的玩意儿，我真要的那个排在第二页底部。|最离谱的是「$」多打个空格或换个大小写就查无此人，chat，都什么年代了还这么挑食？",
            "搜东西的黄金时间就两秒，搜不准大家就会放弃搜索回去人肉翻目录。|把「$」的匹配、排序权重和空状态打磨准，搜啥就得把最像的顶第一条。",
            "我说的就是从我知道要找什么，到「$」真把它送到我眼前，这中间有多折腾。|真轮到急着找东西的时候，「$」好不好用一下就原形毕露了。|让「$」对模糊词、排序和边界输入都聪明点，别把最匹配的结果埋底下了。",
            "I literally know the exact item is in there, I type it into $, and I'm still scrolling line by line. Bro, why am I doing the computer's job?|Imagine hitting enter in $ and getting twenty vague maybe-matches while the exact hit is buried on page two.|If one stray space or capital letter breaks $, chat, it's way too fragile.",
            "Measure $ by how fast I go from knowing what I want to seeing it at the very top.|Tighten matching, ranking, and edge cases in $ so the right result lands first."
        ),
        new Scene(
            "内容润色组","the writing and copy squad",
            @"翻译|文案|邮件|文章|故事|小说|润色|剧本|台词|介绍信|简历|文档|translate|copy|email|article|story|script|resume|polish|docs|readme",
            "把「$」大声念一遍，|就「$」这段文字，|看「$」的语气和结构，",
            "我把「$」拿起来念一遍，念到一半还得停下来找主语：等一下，开头说话那个人去哪了？他还在这句话里吗？|把名字盖住光读「$」前两句，还能不能听出来是谁在跟谁讲话？那种人味儿跟翻译腔差得可太远了。|要是「$」满篇都是正确的废话、铺垫三段还没进正题，bro，读者滑到第二行就关掉了。",
            "好文字读起来像对面坐着个聪明人在跟你聊，烂文字像机器把词典搅碎了吐出来。|帮「$」把多余的虚词拧干，句句落到点子上，保留原本的魂。",
            "我在意的是读完「$」最后一句，开头最想传达的那个点还在不在。|就「$」这块，真拿给对面那个人看，他读完会怎么接下一句？|把「$」的节奏、人味儿和信息密度拉满，去掉生硬的机翻感。",
            "Read $ out loud once—if I lose track of who's talking halfway through a sentence, we lost the reader.|Cover the title and read the first two lines of $: does it sound like a real human talking, or a corporate robot reading a brochure?|If $ burns three paragraphs warming up before making its point, bro, everybody already scrolled past.",
            "Check $ from first line to last: does the core message still punch hard at the end?|Cut the stiffness out of $ and make every sentence carry real voice and clarity."
        ),
        new Scene(
            "架构重构组","the architecture and code crew",
            @"重构|架构|代码|函数|模块|脚本|接口|逻辑|程序|项目|插件|refactor|architecture|code|function|module|script|api|interface|logic|plugin|codebase",
            "沿着「$」的调用链走一遍，|就「$」这块代码结构，|盯住「$」的边界，",
            "你想象下个月有人回来改「$」，点进一个函数、跳到另一个文件、再跳一次，欸，怎么又绕回刚才那一行了？兄弟，这是传送门吗？|我从入口一路跟进「$」，走到一半突然愣住：等会儿，这个状态到底是谁在外面偷偷改的？刚才还在我眼皮底下呢。|最怕改「$」一小块逻辑，结果牵一发动全身把隔壁八个不相关的模块全拉下水，chat，解耦就是为了不拆炸弹。",
            "好的「$」像乐高模块，拆哪块换哪块；烂的像一碗拌匀的意大利面，拉一根全碗动。|把「$」的职责切干净、数据流捋直，让下一次改动不靠猜。",
            "我就想把「$」从头捋到尾，哪一步管哪一块清清楚楚、严丝合缝。|真到下一次回来碰「$」的时候，能不能十秒钟认出来该改哪儿？|保持「$」干净、可维护、边界清晰，别为了省两行代码埋大雷。",
            "Picture someone coming back to $ next month: click one function, jump files, jump again, and boom—right back where they started. Bro, is this a codebase or a portal gun?|I'm tracing $ from the entry point and suddenly a value mutates out of thin air—who touched it, chat?|If changing one line in $ sets off three unrelated modules like a tripwire, the boundaries aren't clean yet.",
            "Walk $ end to end so every responsibility and data path is crystal clear.|Leave $ clean enough that future-you knows exactly where to look in ten seconds."
        ),
        new Scene(
            "视觉创意组","the visual design crew",
            @"设计|海报|图片|插画|照片|图标|壁纸|封面|视频|logo|design|poster|image|icon|cover|banner|thumbnail|video",
            "退后两步扫一眼「$」，|就「$」的视觉抓力，|看「$」的第一印象，",
            "我往后退两步扫一眼「$」，最先撞进眼睛的是什么？等我凑近了才能看出来的东西，跟隔老远就能抓住我的东西，完全是两个级别。|想象我在信息流里刷、刷、刷，突然手停在「$」这儿又往回划了一下——为什么偏偏停在这儿？对，就找这个记忆点。|要是「$」元素堆得满满当当却没有一个记忆锚点，bro，看三秒转头就忘了长啥样。",
            "视觉就像直播间封面，前零点五秒抓不住人，后面细节画得再细也没人点进来。|把「$」的焦点、构图和辨识度拉出来，绝不要平庸的模板感。",
            "我就想知道，「$」有没有那个让人愿意多停两秒的辨识度？|第一眼抓住我，第二眼还能看出巧思，「$」这就 cook 到了。|立住「$」的视觉记忆点，干净利落、过目不忘。",
            "Step back two feet and glance at $—what hits your eye first? Stuff you only notice up close is a totally different league from instant impact.|Picture scrolling fast and suddenly stopping my thumb on $—why right there? That's the hook we need.|If $ packs ten decent elements with zero focal anchor, bro, nobody remembers it five seconds later.",
            "Does $ have that instant hook that makes someone pause for a second look?|First glance grabs you, second glance rewards you—that's when $ is really cooking."
        ),
        new Scene(
            "技术选型组","the decision and tradeoff crew",
            @"对比|比较|区别|怎么选|推荐|哪个好|优缺点|选型|compare|comparison|versus|\bvs\b|tradeoff|recommend|which one|pros and cons",
            "把「$」拉到同一张桌上比，|就「$」这个选择，|聊到「$」的取舍，",
            "你把「$」里几个选项分开讲，我听完第一个觉得牛，听完第二个也觉得牛。等一下，我怎么听完比刚才更难选了，bro？|每个方案单拎出来都能吹半天，真放到同一个真实场景里碰一碰，谁让我少踩坑、少折腾，这个才值钱。|别给我端水说「各有优劣看需求」，chat，我问「$」就是想听你结合场景拍板指出真正分水岭。",
            "选型不是背参数表，是提前看清选了 A 要背什么债、选了 B 要交什么学费。|把「$」的硬伤、临界点和适用边界摆上桌，别打太极。",
            "我要是真照这个选了「$」，最可能在哪一刻后悔？想透这句差别就出来了。|我想看清楚的就是，在「$」里多拿到那点好处，另一头到底让出了什么。|给出「$」清晰的分水岭和明确建议，让我看完就能拍板。",
            "You hype Option A, then you hype Option B, and now I'm somehow more stuck on $ than before I asked, bro.|Every option looks clean in a bullet list—put them head-to-head in a real workflow and show me which one saves me headaches.|Skip the diplomatic 'it depends' fluff on $; show me the real breaking point where one clearly wins.",
            "Ask the real question on $: if I pick this one today, what moment makes me regret it later?|Lay out the exact trade-off on $ so I can make the call right now."
        )
    };
}
