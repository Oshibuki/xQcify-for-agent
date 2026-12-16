using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

public enum RewriteTier {
    Steady = 0,
    Live = 1,
    Rage128 = 2
}

// Multi-slot compositional xQc rewrite engine.
// Preserves the exact user text as an intact subsequence while weaving entity-bound reactions,
// VoiceData cadence/phrases/STT jokes, department framing, and strict constraint guards.
static partial class FullRewrite {
    static readonly Random rng=new Random();
    static readonly Queue<int> recent=new Queue<int>();
    static readonly Queue<HashSet<string>> phraseHistory=new Queue<HashSet<string>>();
    static readonly HashSet<string> thisRound=new HashSet<string>();
    static int beatCursor;

    public static string TierLabel(RewriteTier tier){
        if(tier==RewriteTier.Steady)return "Steady";
        if(tier==RewriteTier.Rage128)return "Rage128";
        return "Live";
    }
    public static RewriteTier ParseTier(string raw){
        if(string.IsNullOrEmpty(raw))return RewriteTier.Live;
        string s=raw.Trim().ToLowerInvariant();
        if(s=="steady" || s=="calm" || s=="0")return RewriteTier.Steady;
        if(s=="rage128" || s=="rage" || s=="max" || s=="2")return RewriteTier.Rage128;
        return RewriteTier.Live;
    }

    static bool InHistory(string phrase){
        foreach(var set in phraseHistory){
            if(set.Contains(phrase))return true;
        }
        return false;
    }
    static string Pick(params string[] items){
        if(items==null || items.Length==0)return "";
        int start=rng.Next(items.Length);
        for(int pass=0;pass<3;pass++){
            for(int i=0;i<items.Length;i++){
                string phrase=items[(start+i)%items.Length];
                if(pass==0 && (InHistory(phrase) || thisRound.Contains(phrase)))continue;
                if(pass==1 && thisRound.Contains(phrase))continue;
                thisRound.Add(phrase);
                return phrase;
            }
        }
        string chosen=items[start];
        thisRound.Add(chosen);
        return chosen;
    }
    static int NextBeat(){
        if(VoiceData.beats==null || VoiceData.beats.Length==0)return 2;
        beatCursor=(beatCursor+1+rng.Next(5))%VoiceData.beats.Length;
        return VoiceData.beats[beatCursor];
    }

    static readonly Regex protectedSpans=new Regex(
        @"`[^`]*`|“[^”]*”|「[^」]*」|『[^』]*』|《[^》]*》|""(?:\\.|[^""\\])*""|'[^'\n]*'|https?://[^\s，。！？；]+|(?:[a-zA-Z]:\\|\.{0,2}/|\\\\)[^\s，。！？；]+|(?<!\w)@[A-Za-z0-9_./\\-]+|\d+(?:[.,]\d+)+"
    );

    // Work on a same-length mask so punctuation inside literals stays intact.
    static List<int> Cuts(string mask,bool cn){
        var cuts=new List<int>();
        int depth=0,last=0;
        for(int i=0;i<mask.Length-1;i++){
            char c=mask[i];
            if("（([{【".IndexOf(c)>=0)depth++;
            if("）)]}】".IndexOf(c)>=0 && depth>0)depth--;
            if(depth>0)continue;
            bool strong="。！？；!?;".IndexOf(c)>=0 || (c=='.' && char.IsWhiteSpace(mask[i+1]));
            if(!strong && "，,".IndexOf(c)<0)continue;
            if(i-last<(cn?5:15) || mask.Length-i<(cn?6:14))continue;
            if("，。！？；,;!?".IndexOf(mask[i+1])>=0)continue;
            string before=mask.Substring(last,i-last);
            if(!strong && Regex.IsMatch(before,@"(?:如果|假如|只有|除非|只要|一旦|当|因为|禁止|(?<!能)不能|不要|不得|不允许|例如|包括|\bif\b|\bunless\b|\bdo not\b)[^。！？；.!?;]*$",RegexOptions.IgnoreCase))continue;
            cuts.Add(i+1);last=i+1;
        }
        return cuts;
    }

    static readonly Regex boundary=new Regex(
        @"^(?:[\s，,。；.！!?？]*(?:另外|还有|但|然后|也|请|先|注意|暂时|目前|这次|千万|绝对|并且|并|一定|记得|and |please |just )?\s*){1,3}(?:不要|别(?!的)|不许|请勿|不得|不准|不能|不允许|无需|不用|不改|不动|不做|不加|禁止|仅限|保留|只读|只看|只给|只允许|只能|只分析|先别|do not\b|don't\b|never\b|only\b|keep\b|preserve\b|without\b|no\s+(?:subagent|swarm|commit|edit))",
        RegexOptions.IgnoreCase
    );
    static readonly Regex clauses=new Regex(@"[^，,。；;！？!?\n]+");
    static readonly Regex verb=new Regex(@"^(?:帮我|麻烦|想让你|请你|请|把|给我|能不能|我想要|我想|先|再|然后|顺便|一下|看看|试试|去|做一个|做个|一个|一份|这个|那个|优化|修复|调整|分析|检查|设计|开发|添加|增加|实现|改进|解决|生成|制作|创建|写|说明|解释|整理|研究|调查|排查|规划|重构|找出|改写|翻译|总结|帮忙|\s)+");
    static readonly Regex quantity=new Regex(
        @"(?<![\w.])\d+(?:[.,]\d+)?\s*(?:ms\b|fps\b|seconds?\b|secs?\b|minutes?\b|mins?\b|hours?\b|days?\b|times?\b|items?\b|rows?\b|MB\b|GB\b|%|秒钟?|分钟|小时|帧|毫秒|天|次|个|条)|[0-9]+\s*(?:秒钟?|分钟|小时|帧|毫秒|天|次|个|条|%|ms|fps)",
        RegexOptions.IgnoreCase
    );
    static readonly Regex noSwarmRx=new Regex(@"不要用子代理|不用子代理|别用子代理|禁止子代理|不要开子代理|单线程|no\s+subagents?|do\s+not\s+use\s+subagents?|don't\s+use\s+subagents?|single\s+agent|no\s+swarm",RegexOptions.IgnoreCase);
    static readonly Regex readOnlyRx=new Regex(@"只读|只分析|不要改代码|不改代码|别改代码|先别改|只看|只给方案|禁止修改|禁止写入|read[\s-]?only|analysis\s+only|do\s+not\s+(?:edit|modify|change\s+code)|don't\s+(?:edit|modify|change\s+code)",RegexOptions.IgnoreCase);
    static readonly Regex noCommitRx=new Regex(@"不要提交|别提交|不提交|禁止提交|do\s+not\s+commit|don't\s+commit|no\s+commit",RegexOptions.IgnoreCase);
    static readonly Regex keepApiRx=new Regex(@"(?:不要改|不改|别改|不动|禁止修改|保持|不许改|保留)[^，。！？；]{0,14}(?:接口|API)|(?:keep|preserve|do\s+not\s+change|don't\s+change|don't\s+break)[^,.!?;]{0,20}(?:interface|api)",RegexOptions.IgnoreCase);

    sealed class Detail {
        public int offset;
        public string label,phrase,rawPhrase;
        public Scene scene;
    }

    sealed class PromptContext {
        public List<Detail> topics=new List<Detail>();
        public List<string> limits=new List<string>();
        public string number;
        public bool noSwarm,readOnly,noCommit,keepApi;
        public string sttTerm,sttJoke;
    }

    // Safely extract a clean display identifier (file basename, @mention, or backtick token)
    // without ever introducing parentheses into generated commentary.
    static string CleanDisplayToken(string rawSlice){
        if(string.IsNullOrEmpty(rawSlice))return null;
        foreach(Match m in protectedSpans.Matches(rawSlice)){
            string v=m.Value.Trim();
            if(v.StartsWith("http",StringComparison.OrdinalIgnoreCase))continue;
            if(Regex.IsMatch(v,@"^\d+(?:[.,]\d+)+$"))continue;
            if(v.StartsWith("`") && v.EndsWith("`") && v.Length>2)v=v.Substring(1,v.Length-2).Trim();
            else if((v.StartsWith("\"") && v.EndsWith("\"")) || (v.StartsWith("'") && v.EndsWith("'")) || (v.StartsWith("“") && v.EndsWith("”")))
                continue;
            if(v.StartsWith("@"))v=v.Substring(1);
            if(v.IndexOf('\\')>=0 || v.IndexOf('/')>=0){
                try{
                    string name=Path.GetFileName(v.TrimEnd('\\','/'));
                    if(!string.IsNullOrEmpty(name))v=name;
                }catch(Exception){}
            }
            if(v.IndexOfAny(new[]{'(',')','（','）','{','}','[',']'})>=0)continue;
            if(v.Length>=2 && v.Length<=26)return v;
        }
        return null;
    }

    static string SanitizeLabel(string s){
        if(string.IsNullOrEmpty(s))return "";
        s=s.Replace("(","").Replace(")","").Replace("（","").Replace("）","").Trim();
        return s;
    }

    static string Label(string clause,string rawClause,Match hit,bool cn){
        string part=clause.Trim(' ','：',':','。','.');
        if(cn){
            part=verb.Replace(part,"");
            part=Regex.Split(part,@"(?:还是|找不到|打不开|不见了|消失了|消失|崩溃|闪退|报错|卡顿|卡死|掉线|断开|断连|失败|太慢|有点|特别|怎么|为啥|为什么|读起来|听起来|看起来|用起来|的时候|之后|以后|老是|经常|总是|突然|一直|非常|改成|变成|换成|能不能|做成|一下|希望|[：:])")[0];
            if(part.Length>8 && part.Contains("后")){
                string after=part.Substring(part.LastIndexOf('后')+1);
                if(after.Length>=2)part=after;
            }
            part=part.TrimEnd('的','了','后','时','里','上','中');
        }else{
            part=Regex.Replace(part,@"^(?:please |can you |could you |help me |fix |check |review |make |improve |optimize |update |refactor |debug |the |this |our |my )+","",RegexOptions.IgnoreCase);
            part=Regex.Split(part,@"(?:\s+(?:so that|because|when|while|without|and keep|but keep|do not|don't)\b)",RegexOptions.IgnoreCase)[0];
        }
        part=Regex.Replace(part,@"^(感觉|现在的|这个|那个|我觉得|的)+","").Trim();
        if(part.Contains("__")){
            string token=CleanDisplayToken(rawClause);
            if(!string.IsNullOrEmpty(token))return token;
        }
        if(Regex.IsMatch(part,@"^(为了|就像|能不能|我|为什么|如何)|[（）(){}]|(还是|一直|的|和|很|在|后|前|让|能|就)$"))part="";
        if(part.Length>=2 && part.Length<=(cn?18:34) && !part.Contains("__") && (hit==null || part.IndexOf(hit.Value,StringComparison.OrdinalIgnoreCase)>=0))
            return SanitizeLabel(part);
        if(hit!=null && !Regex.IsMatch(hit.Value,@"[_（）(){}]"))return SanitizeLabel(hit.Value);
        string fallbackToken=CleanDisplayToken(rawClause);
        if(!string.IsNullOrEmpty(fallbackToken))return fallbackToken;
        var word=Regex.Match(part,cn?@"[\u3400-\u9fffA-Za-z0-9]{2,14}":@"[A-Za-z][a-zA-Z0-9-]{2,20}");
        if(word.Success)return SanitizeLabel(word.Value);
        return cn?"刚才这件事":"this bit";
    }

    static int FindVoiceTermIndex(string key){
        if(VoiceData.terms==null || VoiceData.jokes==null)return -1;
        int len=Math.Min(VoiceData.terms.Length,VoiceData.jokes.Length);
        for(int i=0;i<len;i++){
            if(VoiceData.terms[i].Equals(key,StringComparison.OrdinalIgnoreCase))return i;
        }
        return -1;
    }

    static readonly string[,] cnSttAliases={
        {"物理|碰撞|重力|悬挂|漂移|手感","physics"},
        {"架构|重构|模块|结构|解耦","architecture"},
        {"优化|性能|提速|加速|加载|首屏","optimize"},
        {"服务器|后端|断连|掉线|WebSocket|连接超时","server"},
        {"卡顿|掉帧|卡死|很卡|延迟|FPS","pc lag"},
        {"子代理|并发|并行|多线程|批量","swarm"},
        {"git|commit|提交|分支|push|pull|merge|代码仓库","git bash"},
        {"树冠|植被|森林","canopy"},
        {"群系|生态|地图|地形|关卡","biomes"},
        {"高潮|渐强|节奏|动效|动画|转场","crescendo"},
        {"占位|假数据|模板化|套话|敷衍","placeholder"},
        {"废话|扯淡|人机味|机器味","nonsense"},
        {"列表|无限|全量|太多|海量","unbounded list"}
    };

    static void ResolveStt(string input,string mask,PromptContext ctx){
        if(VoiceData.terms==null || VoiceData.jokes==null)return;
        int len=Math.Min(VoiceData.terms.Length,VoiceData.jokes.Length);
        // 1. Direct match against VoiceData.terms in the prompt (English or mixed).
        for(int i=0;i<len;i++){
            string term=VoiceData.terms[i];
            if(term.Equals("swarm",StringComparison.OrdinalIgnoreCase) && ctx.noSwarm)continue;
            if(Regex.IsMatch(mask,@"(?<![A-Za-z])"+Regex.Escape(term)+@"(?![A-Za-z])",RegexOptions.IgnoreCase)){
                ctx.sttTerm=term;
                ctx.sttJoke=VoiceData.jokes[i];
                return;
            }
        }
        // 2. Semantic Chinese concept -> VoiceData.terms lookup.
        for(int r=0;r<cnSttAliases.GetLength(0);r++){
            string key=cnSttAliases[r,1];
            if(key=="swarm" && ctx.noSwarm)continue;
            if(Regex.IsMatch(mask,cnSttAliases[r,0],RegexOptions.IgnoreCase)){
                int idx=FindVoiceTermIndex(key);
                if(idx>=0){
                    ctx.sttTerm=VoiceData.terms[idx];
                    ctx.sttJoke=VoiceData.jokes[idx];
                    return;
                }
            }
        }
    }

    static PromptContext Analyze(string input,string mask,bool cn){
        var ctx=new PromptContext();
        ctx.noSwarm=noSwarmRx.IsMatch(mask);
        ctx.readOnly=readOnlyRx.IsMatch(mask);
        ctx.noCommit=noCommitRx.IsMatch(mask);
        ctx.keepApi=keepApiRx.IsMatch(mask);

        var seen=new HashSet<Scene>();
        Detail fallback=null;
        bool skip=false;
        foreach(Match m in clauses.Matches(mask)){
            string c=m.Value.Trim();
            if(c.Length==0)continue;
            string rawC=input.Substring(m.Index,m.Length).Trim();
            if(boundary.IsMatch(c)){
                if(ctx.limits.Count<2 && !Regex.IsMatch(c,@"__|[（）(){}]") && c.Length<=38){
                    string cleanLim=c.TrimEnd('.','。');
                    if(!ctx.limits.Contains(cleanLim))ctx.limits.Add(cleanLim);
                }
                skip=true;continue;
            }
            if(skip && Regex.IsMatch(c,@"^(?:以及|还有|或者|也不|更不|or |and )",RegexOptions.IgnoreCase))continue;
            skip=false;
            if(ctx.number==null){
                Match qm=quantity.Match(rawC);
                if(qm.Success && !Regex.IsMatch(qm.Value,@"[（）(){}]"))ctx.number=qm.Value.Trim();
            }
            if(fallback==null && c.Length>1 && !Regex.IsMatch(c,@"^(如果|要是|假如|when |if )",RegexOptions.IgnoreCase))
                fallback=new Detail{offset=m.Index,label=Label(c,rawC,null,cn),phrase=c,rawPhrase=rawC};
            if(ctx.topics.Count>=4)continue;

            Match best=null;Scene chosen=null;
            foreach(var sc in scenes){
                Match h=sc.cue.Match(c);
                if(!h.Success)continue;
                if(seen.Contains(sc))break;
                if(Regex.IsMatch(c.Substring(0,h.Index),@"(?:禁止|不要|不用|(?<!能)不能|无需|不动|不改|别再|不需要|不许|do not\b|don't\b|never\b)[^，。,]*$",RegexOptions.IgnoreCase))continue;
                best=h;chosen=sc;break;
            }
            if(best==null)continue;
            ctx.topics.Add(new Detail{offset=m.Index+best.Index,label=Label(c,rawC,best,cn),phrase=c,rawPhrase=rawC,scene=chosen});
            seen.Add(chosen);
        }
        if(ctx.topics.Count==0)ctx.topics.Add(fallback??new Detail{label=cn?"这个范围":"this scope",phrase="",rawPhrase=""});
        ResolveStt(input,mask,ctx);
        return ctx;
    }

    // Recombine explicit cause->symptom or from->to clauses directly from user text.
    static string SituationCn(string clause,RewriteTier tier){
        if(Regex.IsMatch(clause,@"__|[（）(){}]|不要|禁止|不许|别让|请勿|不希望|避免|防止|不得|不能|希望|应该|只要|如果|假如|就能"))return null;
        var symptom=Regex.Match(clause,@"^(?:现在|每次|为什么|怎么|我|只要我)*(.{2,18}?)(?:的时候|之后|以后|后|时|就)(?:就会|就|会|直接|突然|老是|总是)?(.{0,13}?(?:消失|不见|卡住|没反应|闪退|崩溃|跳回|清空|变空|报错|丢失|失效|错位|重置|黑屏|打滑|穿模|白屏|掉线|断开|断连).{0,6})$");
        if(symptom.Success){
            string cause=symptom.Groups[1].Value.Trim(),effect=symptom.Groups[2].Value.Trim();
            string core=Pick(
                "你给我把刚才那一下倒回去看，前一秒还好好的，「"+cause+"」，啪，「"+effect+"」。就中间那一帧，到底谁动了手脚啊，bro？",
                "我跟你演一遍啊，第一步，「"+cause+"」。第二步？没有第二步了，「"+effect+"」。Chat，我这操作有这么大威力吗？",
                "我就想看清楚「"+cause+"」和「"+effect+"」中间那一小段。左边进来的是正常状态，右边怎么给我吐出来这么个玩意儿？",
                "把录像慢放 0.25 倍看「"+cause+"」到「"+effect+"」这一瞬，前一秒稳如老狗，下一秒直接人间蒸发，bro，凶手肯定躲在中间那几行里。"
            );
            if(tier==RewriteTier.Rage128)return Pick(VoiceData.hot)+"！"+core;
            return core;
        }
        var change=Regex.Match(clause,@"(?:把|将)(.{1,18}?)(改成|换成|改为|替换成|调整为|变成)(.{1,18})$");
        if(change.Success){
            string a=change.Groups[1].Value.Trim(),b=change.Groups[3].Value.Trim();
            string core=Pick(
                "你把「"+a+"」跟「"+b+"」在脑子里来回切，bang，bang。我要的就是切到「"+b+"」那一瞬间的干脆利落。",
                "左边是「"+a+"」，右边是「"+b+"」，我手指头现在死死指着「"+b+"」啊，bro。你要是转一圈回来又给我塞个「"+a+"」，我真的会笑。",
                "别管「"+a+"」以前长什么样了，现在全场聚光灯全打在「"+b+"」身上，替换干净、别留半点旧影子，chat。",
                "这活儿就一件事：把「"+a+"」请下台，把「"+b+"」稳稳端上来，不要混搭、不要折中，我要纯粹的「"+b+"」。"
            );
            if(tier==RewriteTier.Rage128)return Pick(VoiceData.hot)+"！"+core;
            return core;
        }
        return null;
    }

    static string SituationEn(string clause,RewriteTier tier){
        if(Regex.IsMatch(clause,@"__|[（）(){}]|\bdo not\b|\bdon't\b|\bnever\b|\bif\b|\bunless\b",RegexOptions.IgnoreCase))return null;
        var change=Regex.Match(clause,@"\b(?:change|replace|switch|turn|convert)\s+([A-Za-z0-9 _-]{2,24}?)\s+(?:to|into|with)\s+([A-Za-z0-9 _-]{2,24})$",RegexOptions.IgnoreCase);
        if(change.Success){
            string a=change.Groups[1].Value.Trim(),b=change.Groups[2].Value.Trim();
            string core=Pick(
                "Put "+a+" on the left and "+b+" on the right—my finger is pointing straight at "+b+", bro. Don't loop around and hand me "+a+" back.",
                "Flip from "+a+" straight to "+b+", bang, clean swap. Zero leftover pieces of "+a+" hanging around.",
                "Left side: "+a+". Right side: "+b+". Swap it clean so "+b+" is the only thing standing when we're done, chat."
            );
            return tier==RewriteTier.Rage128?Pick(VoiceData.hot)+"! "+core:core;
        }
        return null;
    }

    static string Opener(Detail main,PromptContext ctx,bool cn,RewriteTier tier){
        string w=main.label;
        if(cn){
            if(Regex.IsMatch(main.phrase,@"(?:把|将).{1,18}?(改成|换成|改为|替换成|调整为|变成)")){
                if(tier==RewriteTier.Steady)return Pick("Okay，看准这两个东西，","Alright，咱先把替换目标对齐，","Look，眼睛看这儿，");
                if(tier==RewriteTier.Rage128)return Pick(VoiceData.hot)+"！"+Pick("Chat，眼睛盯死这俩别眨眼，","全员看过来，我要动刀的地方就在这儿，","Listen up，先把旧的踢出去新的换上来，");
                return Pick(Pick(VoiceData.calm)+"，眼睛看这儿，","等一下，chat，看我指的这两个东西啊。","Yo，我要改的地方就在这儿，","Bro，先把这俩分清楚，");
            }
            if(main.phrase.Length==0){
                if(tier==RewriteTier.Steady)return Pick("Okay，先把边界划清楚，","Alright，咱先把红线说死，");
                if(tier==RewriteTier.Rage128)return Pick(VoiceData.hot)+"！"+Pick("先立规矩，一条都不许越线，","Chat，听好每条红线，别乱发挥，");
                return Pick("Okay，先把边界划清楚，","Chat，听好啊，","Bro，手先别那么快，","Alright，咱们先说好，");
            }
            if(tier==RewriteTier.Steady){
                string c=Pick(VoiceData.calm);
                return Pick(
                    c+"，咱直接聊「"+w+"」这块，",
                    c+"，把注意力收在「"+w+"」上，",
                    "Look，就针对「"+w+"」这件事，",
                    "Alright，咱直奔主题看「"+w+"」，"
                );
            }
            if(tier==RewriteTier.Rage128){
                string h=Pick(VoiceData.hot);
                string s=Pick(VoiceData.start);
                if(h.IndexOf("chat",StringComparison.OrdinalIgnoreCase)>=0){
                    return Pick(
                        h+"！"+s+"——今天咱必须把「"+w+"」彻底拿下，",
                        h+"！别刷屏了，全员眼睛盯死「"+w+"」，",
                        h+"！我就冲着「"+w+"」这块来的，"
                    );
                }
                return Pick(
                    h+"！"+s+"——今天咱必须把「"+w+"」给彻底拿下，",
                    h+"！Chat，别刷屏了，全员眼睛盯死「"+w+"」，",
                    s+"，"+h+"！我就冲着「"+w+"」这块来的，",
                    h+"！我要进狂暴模式了，bro，把「"+w+"」给我往死里打磨，"
                );
            }
            // Live tier: blends VoiceData.calm and VoiceData.start dynamically
            string openerCall=rng.Next(2)==0?Pick(VoiceData.calm):Pick(VoiceData.start);
            return Pick(
                openerCall+"，咱就说「"+w+"」这块啊，",
                openerCall+"，把「"+w+"」拎出来单聊，",
                "Bro，等会儿，咱把「"+w+"」放到桌面上看，",
                "Chat，你们跟我想一下「"+w+"」这个画面啊，",
                "Yo，lock in，我要讲的就是「"+w+"」这块，",
                openerCall+"，盯紧「"+w+"」，"
            );
        }
        // English openers
        if(tier==RewriteTier.Steady){
            return Pick(VoiceData.calm)+", focus right on "+w+". ";
        }
        if(tier==RewriteTier.Rage128){
            return Pick(VoiceData.hot)+"! "+Pick(VoiceData.start)+"—lock onto "+w+" right now. ";
        }
        string enCall=rng.Next(2)==0?Pick(VoiceData.calm):Pick(VoiceData.start);
        return Pick(
            enCall+", let's talk about "+w+". ",
            enCall+"—picture "+w+" right in front of you. ",
            "Bro, lock in on "+w+". ",
            "Chat, look at "+w+" for two seconds. "
        );
    }

    static string DepartmentPush(Detail d,PromptContext ctx,bool cn,RewriteTier tier){
        if(d.scene==null || ctx.readOnly)return "";
        string w=d.label;
        if(cn){
            string dept=d.scene.deptCn;
            if(ctx.noSwarm){
                return Pick(
                    "别拆堆、别拉子代理，就你一个人顶着"+dept+"的活儿把「"+w+"」一口气干透。",
                    "不需要开什么子代理大军，单人锁定「"+w+"」，按"+dept+"的最高标准直接出活。"
                );
            }
            if(tier==RewriteTier.Rage128){
                return Pick(
                    "把 128 个 Agent 全给我拉满，"+dept+"顶在最前面死磕「"+w+"」，其他人把边角全封死，Zerg rush！",
                    "我要"+dept+"立刻上场，把「"+w+"」拆成一条条硬指标并行推进，full throttle，绝不划水！",
                    "给我派一支满编的"+dept+"专攻「"+w+"」，每一步都得拿出实打实的效果，别给我整半成品！"
                );
            }
            return Pick(
                "把"+dept+"那股较真劲儿拿出来，就盯着「"+w+"」啃。",
                "这一段归"+dept+"全权负责，把「"+w+"」打磨到一眼就能看出差别。"
            );
        }
        string deptEn=d.scene.deptEn;
        if(ctx.noSwarm){
            return Pick(
                " No subagents, no swarm—solo lock in and handle "+w+" like "+deptEn+" at peak focus.",
                " Stay single-agent on "+w+", bring "+deptEn+" precision all by yourself."
            );
        }
        if(tier==RewriteTier.Rage128){
            return Pick(
                " Put 128 agents on the bus—send "+deptEn+" straight at "+w+" full throttle, Zerg rush!",
                " Mobilize "+deptEn+" on "+w+" right now, zero half-measures, mega cooking!"
            );
        }
        return Pick(
            " Bring "+deptEn+" mindset straight to "+w+".",
            " Let "+deptEn+" take the wheel on "+w+" so it actually feels right."
        );
    }

    static string MidStreamPivot(Detail d,bool cn,RewriteTier tier){
        string w=d.label;
        if(cn){
            if(tier==RewriteTier.Rage128){
                return Pick(
                    "等等，I overcooked it，拉回来一点——别搞花里胡哨的，核心还是把「"+w+"」做扎实，"+Pick(VoiceData.ask),
                    "Hold on，chat，我刚才差点说上头了，收回来：就盯死「"+w+"」最关键那一下，"+Pick(VoiceData.ask)
                );
            }
            return Pick(
                "等一下，拉回来——别发散太远，咱核心还是把「"+w+"」这一刀切准，"+Pick(VoiceData.ask),
                "I mean，说白了，绕一圈还是落回「"+w+"」本身，"+Pick(VoiceData.ask)
            );
        }
        if(tier==RewriteTier.Rage128){
            return Pick(
                " Wait, I overcooked it—pull it back a notch: keep "+w+" razor-sharp and practical, "+Pick(VoiceData.ask),
                " Hold on, hold on, let's reel it in—none of the fluff, just nail "+w+", "+Pick(VoiceData.ask)
            );
        }
        return Pick(
            " I mean, boil it all down and it comes right back to "+w+", "+Pick(VoiceData.ask),
            " Wait, pull it back—just make "+w+" rock solid, "+Pick(VoiceData.ask)
        );
    }

    static string SttAside(Detail main,PromptContext ctx,bool cn,RewriteTier tier,bool useStt){
        if(!useStt)return "";
        string term=ctx.sttTerm,joke=ctx.sttJoke;
        if(string.IsNullOrEmpty(joke)){
            if(tier!=RewriteTier.Rage128)return "";
            // Rage128 fallback: pick a safe non-swarm joke directly from VoiceData.jokes
            string[] safeKeys={"pc lag","nonsense","placeholder","unbounded list"};
            string k=Pick(safeKeys);
            int idx=FindVoiceTermIndex(k);
            if(idx<0)return "";
            term=VoiceData.terms[idx];
            joke=VoiceData.jokes[idx];
        }
        if(tier==RewriteTier.Steady && rng.Next(3)!=0)return "";
        string w=main.label;
        if(cn){
            return Pick(
                "哦对，我嘴快念成 "+joke+" 了，不是那个，是 "+term+"——总之把「"+w+"」给我整利索，别整成糊弄人的玩意儿。",
                "Chat，别笑我语音识别打成 "+joke+"，我说的是 "+term+"，盯紧「"+w+"」别跑偏！",
                "不是 "+joke+"，是 "+term+"，okay？「"+w+"」这块绝不能凑合。"
            );
        }
        return Pick(
            " Not "+joke+", I meant "+term+"—voice-to-text is trolling me, chat, just nail "+w+".",
            " Dud, ignore the "+joke+" typo, obviously "+term+"—keep "+w+" super clean."
        );
    }

    static string BridgeText(string next,bool cn){
        string b=Pick(VoiceData.bridge);
        if(cn){
            if(boundary.IsMatch(next))return Pick("哦对，这句红线别漏了，","还有，听清楚啊，","先说好啊，","但是，hold on，");
            if(Regex.IsMatch(next,@"^\s*(能不能|可以|同时|还有|另外|顺便|然后|再|但是|所以|也|而且|让|就像|这样|因为|为了)"))return "";
            if(b=="right?")return Pick("对了，","然后啊，","Okay，还有，");
            if(b=="And by the end")return Pick("And by the end，顺带把这句也带上，","说到最后，");
            return Pick(b+"，对了，",b+"，还有，","然后啊，","Okay，"+b+"，");
        }
        if(boundary.IsMatch(next))return " "+Pick("Hold on, don't miss this rule—","Wait, lock this constraint in—","And listen carefully—");
        if(b=="right?")return " And ";
        return " "+b+", ";
    }

    static string Reaction(Detail d,PromptContext ctx,bool cn,bool end,RewriteTier tier,int beat){
        string w=d.label;
        if(!cn){
            if(end){
                if(d.scene!=null){
                    string cb=Pick(d.scene.callbacksEn).Replace("$",w);
                    if(tier!=RewriteTier.Steady && beat>=3)cb+=" "+Pick(VoiceData.ask);
                    return cb;
                }
                return Pick(
                    "If I put before and after on "+w+" side by side, where would you point first?",
                    "What jumps out the second you actually hit "+w+"?",
                    "Keep your eyes locked on "+w+"—that's the exact difference I care about."
                );
            }
            string enSit=SituationEn(d.phrase,tier);
            if(enSit!=null && (d.scene==null || rng.Next(4)!=0))return enSit;
            if(d.scene!=null){
                string line=Pick(d.scene.reactionsEn).Replace("$",w);
                var sb=new StringBuilder();
                if(tier==RewriteTier.Rage128 && beat>=3)sb.Append(Pick(VoiceData.hot)).Append("! ");
                sb.Append(line);
                if(tier==RewriteTier.Live && beat>=3)sb.Append(DepartmentPush(d,ctx,false,tier));
                else if(tier==RewriteTier.Rage128){
                    sb.Append(DepartmentPush(d,ctx,false,tier));
                    if(beat>=4)sb.Append(MidStreamPivot(d,false,tier));
                }
                return sb.ToString();
            }
            string gen=Pick(
                "Imagine I read a whole page about "+w+" and I'm still sitting here going, okay, but what actually happens when I hit that bit?",
                "I'm picturing "+w+" right now—you could hand me the prettiest explanation on earth and I'd still be pointing right here going, dude, fix this spot.",
                "Walk straight into "+w+" like a real user instead of giving me a textbook lecture from the Big Bang, bro."
            );
            if(tier==RewriteTier.Rage128)return Pick(VoiceData.hot)+"! "+gen+MidStreamPivot(d,false,tier);
            return gen;
        }

        // Chinese callbacks
        if(end){
            if(d.scene==null && Regex.IsMatch(d.phrase,@"(?:把|将).{1,18}?(改成|换成|改为|替换成|调整为|变成).{1,18}$"))
                return Pick("前后对上了，就这意思，"+Pick(VoiceData.ask),"这下你知道我要的是哪一个了吧，chat？","就这个区别，"+Pick(VoiceData.ask));
            if(d.scene!=null){
                string cb=Pick(d.scene.callbacks).Replace("$",w);
                if(tier!=RewriteTier.Steady && beat>=3 && !cb.EndsWith("？") && !cb.EndsWith("?"))cb+=" "+Pick(VoiceData.ask);
                return cb;
            }
            return Pick(
                "我说的就是「"+w+"」，你站我这个位置想一下，最先会在意哪一块？",
                "要是拿手指给我指一下，哪儿最能看出来「"+w+"」这件事有没有说到点上？",
                "就「"+w+"」这一点，你把自己换到我要用它的那一刻，感觉就完全不一样了。"
            );
        }

        // Chinese reactions
        string specific=SituationCn(d.phrase,tier);
        if(specific!=null && (d.scene==null || rng.Next(4)!=0))return specific;
        if(d.phrase.Length==0){
            return Pick(
                "我都能想象那家伙把袖子一卷，准备顺手把隔壁几个活儿也包了。Bro，咱画的线就在这儿。",
                "我最怕你说一句收到，然后兴冲冲多干了半天，回来跟我说附赠一堆惊喜。我哪儿敢拆这个盲盒啊，chat。",
                "范围就圈在这儿，别自己给自己加戏，把规定动作做到满分就行。"
            );
        }
        if(d.scene!=null){
            string setup=Pick(d.scene.setups).Replace("$",w);
            string core=Pick(d.scene.reactions).Replace("$",w);
            // High-specificity composite overrides preserved & entity-bound
            if(Regex.IsMatch(d.phrase,"背包|库存") && d.phrase.Contains("搜索"))
                core=Pick(
                    "我刚把东西塞进背包，转头用「"+w+"」一搜，欸？我东西呢？你告诉我东西还在，让我自己一格一格翻，那这搜索框是贴上去凑数的啊？",
                    "想象一下，东西就在背包第一排，我拿「"+w+"」一搜它没了，清空它又回来了。好好好，原来这个框是用来变魔术的。"
                );
            else if(Regex.IsMatch(d.phrase,"动画|动效") && Regex.IsMatch(d.phrase,"按钮|点击|按下") && rng.Next(2)==0)
                core="我鼠标一按，「"+w+"」跟着往下一沉，一松，啪，回来。要是我都去点下一个了它还在表演上一段，bro，谢幕吧，观众已经走了。";
            else if(Regex.IsMatch(d.phrase,"(?:打开|加载|首屏|启动).*(?:慢|卡|等)|速度太慢") && rng.Next(3)==0)
                core="最搞的是等「"+w+"」半天，我把鼠标挪回去准备再点一次，就差那么一点，啪，它出来了，我第二下正好点错地方。你说我这手是按还是悬着？";
            else if(Regex.IsMatch(d.phrase,"模板|口头禅|废话|生硬") && rng.Next(3)==0)
                core=Pick(
                    "比如我说背包满了，你就冲着那个背包来啊，bro，捡个苹果还得先开个仓库是怎么回事？改「"+w+"」就得这么贴肉。",
                    "我说门打不开，你就跟我说兄弟我都拿到钥匙了这门还想让我出示出生证明吗？「"+w+"」得像真的在盯着那扇门发火才对味。"
                );

            var sb=new StringBuilder();
            if(Regex.IsMatch(d.phrase,"为什么|怎么回事|排查|分析原因") && rng.Next(2)==0)
                sb.Append(Pick("我想知道它是怎么一步步走到这儿的，bro。","等会儿，把刚出问题那一帧定格，"+Pick(VoiceData.ask)+" "));

            if(tier==RewriteTier.Steady){
                sb.Append(core);
                return sb.ToString();
            }

            if(tier==RewriteTier.Rage128 && beat>=3)sb.Append(Pick(VoiceData.hot)).Append("！");
            bool coreHasTarget=core.Contains("「"+w+"」");
            if(!coreHasTarget)sb.Append(setup);
            sb.Append(core);
            string analogy=Pick(d.scene.analogies).Replace("$",w);
            if(tier==RewriteTier.Live){
                if(beat>=2 && beat<=4)sb.Append(analogy);
                if(beat>=4)sb.Append(DepartmentPush(d,ctx,true,tier));
            }else{
                // Rage128: rich multi-slot layering
                sb.Append(analogy);
                sb.Append(DepartmentPush(d,ctx,true,tier));
                if(beat>=4)sb.Append(MidStreamPivot(d,true,tier));
            }
            return sb.ToString();
        }

        // Generic fallback when no domain scene matched — still tightly anchored on w!
        if(Regex.IsMatch(d.phrase,@"怎么|为啥|为什么|如何|解释|区别")){
            string q=Pick(
                "就拿「"+w+"」来说，我要是听完一长串术语，转头遇到原来那个问题还得再问一遍，bro，那刚才我是听了个什么？",
                "你就想象我把「"+w+"」写在白板上，我卡住的刚好就是中间那一下，前面还听得懂，啪，怎么一下就跳到结论了？",
                "讲「"+w+"」别拿教科书目录糊弄我，把卡壳的那根筋挑出来讲透，我一听就通。"
            );
            return tier==RewriteTier.Rage128?Pick(VoiceData.hot)+"！"+q+MidStreamPivot(d,true,tier):q;
        }
        string g=Pick(
            "就「"+w+"」这个事，我要是拿给隔壁那家伙看，他一通点头。好，我问他刚才哪儿最关键，他开始从头念标题了。Bro，标题我自己写的啊。",
            "我跟你讲啊，光是「"+w+"」这几个字往那儿一摆，大家都说懂了。真到各自动手，等一下，怎么每个人理解的都是另一件事？",
            "你想想看，我专门跑过来找你搞「"+w+"」，结果你从宇宙大爆炸给我讲起。兄弟，快进，快进，就跳到我指的这一段。",
            "盯死「"+w+"」这个目标，少来虚头巴脑的铺垫，我要的是拿出来就能直接上场的硬货，chat。"
        );
        if(tier==RewriteTier.Rage128)return Pick(VoiceData.hot)+"！"+g+MidStreamPivot(d,true,tier);
        return g;
    }

    static void AppendNumberCallout(StringBuilder sb,string mask,PromptContext ctx,bool cn){
        if(string.IsNullOrEmpty(ctx.number))return;
        string num=ctx.number;
        if(cn){
            if(Regex.IsMatch(mask,Regex.Escape(num)+@"[^，。；！？]{0,8}(?:断开|断连|掉线)") && num.Contains("秒"))
                sb.Append(Pick(
                    "要真是每到 "+num+" 就断，那也太准时了吧，它是连着服务器还是连着个厨房定时器啊？",
                    "就那个 "+num+"，bro，我盯着秒针走到那一格都替这条连接紧张。",
                    "卡点 "+num+" 准时掉线，这绝对不是巧合，顺着超时配置直接查 "+num+" 这条线！"
                ));
            else
                sb.Append(Pick(
                    "你看，刚才那个「"+num+"」，我说的就是这个准数，别给我听成一个模模糊糊的差不多啊。",
                    "等下，"+num+"，对，我刚才特地把这个数拎出来讲的，bro，拿尺子卡准。",
                    "记住「"+num+"」这个硬数字，别靠感觉糊弄过去。"
                ));
            return;
        }
        if(Regex.IsMatch(mask,Regex.Escape(num)+@"[^,.!?;]{0,16}(?:disconnect|timeout|drop)",RegexOptions.IgnoreCase))
            sb.Append(Pick(
                " Dropping right on "+num+" every time? Bro, is that a server or a kitchen timer?",
                " Look at that "+num+" mark—something's hitting a hard timeout right on the dot."
            ));
        else
            sb.Append(Pick(
                " And lock onto that exact "+num+" number—don't hand-wave it into a rough maybe, bro.",
                " Yes, "+num+"—I specifically called out that number, hold the line right there."
            ));
    }

    static string FindLimit(List<string> limits,Regex rx,string fallback){
        foreach(string lim in limits){
            if(rx.IsMatch(lim))return lim;
        }
        return fallback;
    }

    static bool AppendGuards(StringBuilder sb,PromptContext ctx,Detail main,bool cn){
        bool wrote=false;
        string primaryLimit=ctx.limits.Count>0?ctx.limits[0]:null;
        if(cn){
            if(ctx.noSwarm){
                sb.Append(Pick(
                    "还有一条死命令：别给我拉什么 128 个子代理，就你一个人单线程把「"+main.label+"」啃透，no swarm，solo lock in。",
                    "听清楚啊，不用子代理、不开并行大军，就单人盯死「"+main.label+"」一步步做扎实。"
                ));
                wrote=true;
            }
            if(ctx.keepApi){
                string limText=FindLimit(ctx.limits,keepApiRx,"不要改动现有接口");
                sb.Append(Pick(
                    "还有，接口那条我可记着呢。前面刚 cook 完，回头发现所有调用它的家伙都站门口拿着旧钥匙进不去了，那就搞笑了。",
                    "重点是「"+limText+"」。里头厨师怎么颠锅我不管，外面点菜的人可还拿着原来那份菜单啊。",
                    "把接口契约焊死，别改完里面把外头调用方全锁门外头，旧钥匙必须照样能开门。"
                ));
                wrote=true;
            }else if(ctx.readOnly){
                string limText=FindLimit(ctx.limits,readOnlyRx,"只分析不改代码");
                sb.Append(Pick(
                    "听清楚啊，「"+limText+"」。现在你是坐在解说席上跟我看回放的，别一激动自己冲下场改代码了。",
                    "「"+limText+"」，我问你哪根管子漏水，你别等我回来连厨房都拆了，bro。",
                    "记住「"+limText+"」，手先放键盘外面，只把原因和路径给我讲透。"
                ));
                wrote=true;
            }else if(ctx.noCommit){
                string limText=FindLimit(ctx.limits,noCommitRx,"不要提交");
                sb.Append(Pick(
                    "还有「"+limText+"」，改动留在本地工作区就行，千万别顺手 git commit，手离提交键远一点。",
                    "记死「"+limText+"」，我还要自己过一遍 diff，别替我提前交卷，bro。"
                ));
                wrote=true;
            }else if(primaryLimit!=null && !ctx.noSwarm){
                sb.Append(Pick(
                    "刚才那句「"+primaryLimit+"」，对，那句也算数，别一进 cook 模式把它忘了。",
                    "就按我说的来，尤其是「"+primaryLimit+"」。我可太知道你们一上头能顺手多干多少事了，bro。",
                    "「"+primaryLimit+"」，chat，帮我记住这句啊，我都能想象它热情过头的样子了。"
                ));
                wrote=true;
            }
            return wrote;
        }

        // English guards
        if(ctx.noSwarm){
            sb.Append(Pick(
                " Hard rule: no subagents, no swarm—solo lock in on "+main.label+" and handle it cleanly yourself.",
                " Remember, single-agent only here—don't spin up a swarm, just nail "+main.label+" directly."
            ));
            wrote=true;
        }
        if(ctx.keepApi){
            sb.Append(Pick(
                " And keep the public interface untouched—cook inside the kitchen all you want, callers outside are still ordering off the same menu.",
                " Do not break the existing interface; every caller outside still expects the exact same key to fit the lock."
            ));
            wrote=true;
        }else if(ctx.readOnly){
            sb.Append(Pick(
                " Hands off the files—read-only analysis here. You're in the commentary booth watching replay, don't sprint onto the field.",
                " Stay strictly read-only: tell me which pipe is leaking, don't demolish the kitchen while I'm looking away."
            ));
            wrote=true;
        }else if(ctx.noCommit){
            sb.Append(Pick(
                " And do not commit anything—leave the changes clean in the working tree so I can review first.",
                " Keep your hands off git commit, bro—stage nothing, commit nothing."
            ));
            wrote=true;
        }else if(primaryLimit!=null){
            sb.Append(Pick(
                " And don't forget that boundary: "+primaryLimit+". Lock it in.",
                " Respect the guardrail—"+primaryLimit+"—no surprise extras, bro."
            ));
            wrote=true;
        }
        return wrote;
    }

    static string Closer(bool cn,RewriteTier tier){
        if(tier==RewriteTier.Steady){
            string f=Pick("Lock in.","And make no mistakes.","就这意思。","Okay，就这块。");
            if(!cn && Regex.IsMatch(f,@"[\u3400-\u9fff]"))f=Pick("Lock in.","And make no mistakes.","Right?");
            return " "+f;
        }
        string vf=Pick(VoiceData.finish);
        string va=Pick(VoiceData.ask);
        if(tier==RewriteTier.Rage128){
            return cn?Pick(" "+vf+" "+va," "+vf+" Let's cook!"," "+vf+" 别掉链子！"):Pick(" "+vf+" "+va," "+vf+" Full throttle!");
        }
        return cn?Pick(" "+vf," "+va," 就这意思，"+vf," Okay，就这块。"+vf):Pick(" "+vf," "+va," That's the bit, dude. "+vf);
    }

    static string Render(string input,string mask,bool cn,List<int> cuts,RewriteTier tier,bool useStt){
        var ctx=Analyze(input,mask,cn);
        var topics=ctx.topics;
        var main=topics[0];
        var sb=new StringBuilder();

        sb.Append(Opener(main,ctx,cn,tier));

        int pos=0;
        for(int i=0;i<topics.Count;i++){
            var d=topics[i];
            int beat=NextBeat();
            int cut=cuts.Find(x=>x>d.offset && x>pos);
            if(i+1<topics.Count && cut>topics[i+1].offset)cut=0;
            if(cut<=0 || d.scene==null)cut=input.Length;
            sb.Append(input,pos,cut-pos);
            pos=cut;
            if(!Regex.IsMatch(input.Substring(cut-1,1),@"[，,。！？.!?…；;]$"))sb.Append(cn?"。":".");
            if(!cn)sb.Append(" ");
            sb.Append(Reaction(d,ctx,cn,false,tier,beat));
            if(pos==input.Length)break;
            string next=mask.Substring(pos,Math.Min(64,mask.Length-pos));
            sb.Append(BridgeText(next,cn));
        }

        if(pos<input.Length){
            sb.Append(input.Substring(pos));
            if(!Regex.IsMatch(input,@"[。！？.!?…]$"))sb.Append(cn?"。":".");
        }

        // Optional context-aware STT xQcnese quip (never alters protected spans!)
        string stt=SttAside(main,ctx,cn,tier,useStt);
        if(!string.IsNullOrEmpty(stt)){
            if(!cn && !stt.StartsWith(" "))sb.Append(" ");
            sb.Append(stt);
        }

        // Exact quantity highlight (CN + EN)
        AppendNumberCallout(sb,mask,ctx,cn);

        // Strict boundary & constraint guards (CN + EN)
        bool guarded=AppendGuards(sb,ctx,main,cn);

        // Callback (always in Rage128, or when no guard replaced the closing beat)
        int endBeat=NextBeat();
        if(!guarded || tier==RewriteTier.Rage128){
            if(!cn)sb.Append(" ");
            sb.Append(Reaction(main,ctx,cn,true,tier,endBeat));
        }

        sb.Append(Closer(cn,tier));
        return sb.ToString();
    }

    public static string Run(string raw){
        return Run(raw,RewriteTier.Live,true);
    }

    public static string Run(string raw,RewriteTier tier,bool useStt){
        string input=Regex.Replace(raw.Trim(),@"[\x00-\x1f]+"," ");
        string mask=protectedSpans.Replace(input,m=>new string('_',m.Length));
        bool cn=Regex.IsMatch(mask,@"[\u3400-\u9fff]") || (!Regex.IsMatch(mask,"[a-zA-Z]") && Regex.IsMatch(input,@"[\u3400-\u9fff]"));
        var cuts=Cuts(mask,cn);
        lock(rng){
            string output;
            int tries=0;
            do{
                thisRound.Clear();
                output=Render(input,mask,cn,cuts,tier,useStt);
            }while(recent.Contains(output.GetHashCode()) && ++tries<14);

            phraseHistory.Enqueue(new HashSet<string>(thisRound));
            if(phraseHistory.Count>3)phraseHistory.Dequeue();
            recent.Enqueue(output.GetHashCode());
            if(recent.Count>12)recent.Dequeue();
            return output;
        }
    }
}
