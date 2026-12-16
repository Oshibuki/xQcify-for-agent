using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Linq;

class Tests {
    static void Assert(bool b,string note){if(!b){Console.WriteLine("FAIL: "+note);Environment.Exit(1);}}
    static bool Kept(string raw,string output){
        int pos=0;
        foreach(char c in output)if(pos<raw.Length && raw[pos]==c)pos++;
        return pos==raw.Length;
    }
    static void CheckInvariants(string raw,string r,string[] protectedParts){
        Assert(Kept(raw,r),"input lost: "+raw);
        foreach(char mark in "（）()")Assert(raw.Count(c=>c==mark)==r.Count(c=>c==mark),"added parentheses: "+r);
        Assert(!r.Any(char.IsControl),"control chars");
        foreach(string part in protectedParts)if(raw.Contains(part))Assert(r.Contains(part),"protected lost: "+part);
    }
    static void Main(){
        Console.OutputEncoding=Encoding.UTF8;
        string sample="帮我优化一下首页的加载速度，顺便调整按钮的动画，不要改动现有接口。";
        string spoken="语音输入的提示词读起来有点生硬，请改写得更自然。";
        string[] tests={
            sample,
            spoken,
            "保留原文（包括标点，不能丢），调用 fn(a, b)，不要提交。",
            "检查 C:\\src\\App.cs，保留“优化一下，别改掉这句话”，不要提交 Git。",
            "如果测试失败，就停止部署。只读检查，禁止写入。",
            "检查 `fn(a, b, c)`、@src/auth.ts 和 https://example.com/a,b?x=12.6，最多处理 3,000 条。",
            "Please fix the animation, keep the interface intact. Do not commit.",
            "优化性能",
            "改写提示词"
        };
        string[] protectedParts={
            "不要改动现有接口","C:\\src\\App.cs","“优化一下，别改掉这句话”","不要提交 Git",
            "如果测试失败，就停止部署。","`fn(a, b, c)`","@src/auth.ts","https://example.com/a,b?x=12.6","3,000","Do not commit."
        };

        // 1. Core invariants + high uniqueness on default Live tier
        foreach(string raw in tests){
            var set=new HashSet<string>();
            for(int i=0;i<100;i++){
                string r=FullRewrite.Run(raw);
                CheckInvariants(raw,r,protectedParts);
                Assert(r.Length>raw.Length+70,"too short "+r);
                set.Add(r);
            }
            Assert(set.Count>=50,"low variation ("+set.Count+") for "+raw);
            Console.WriteLine("Live len "+raw.Length+" -> avg "+set.Average(x=>x.Length).ToString("F0")+" distinct "+set.Count+"/100");
        }

        // 2. Multi-tier differentiation & invariants (Steady < Live < Rage128)
        double avgSteady=0,avgLive=0,avgRage=0;
        for(int i=0;i<60;i++){
            string s=FullRewrite.Run(sample,RewriteTier.Steady,false);
            string l=FullRewrite.Run(sample,RewriteTier.Live,true);
            string r=FullRewrite.Run(sample,RewriteTier.Rage128,true);
            CheckInvariants(sample,s,protectedParts);
            CheckInvariants(sample,l,protectedParts);
            CheckInvariants(sample,r,protectedParts);
            Assert(!s.Contains("128 个 Agent") && !s.Contains("Zerg rush"),"Steady leaked rage swarm: "+s);
            avgSteady+=s.Length; avgLive+=l.Length; avgRage+=r.Length;
        }
        avgSteady/=60.0; avgLive/=60.0; avgRage/=60.0;
        Console.WriteLine("Tier avg lengths: Steady="+avgSteady.ToString("F0")+" Live="+avgLive.ToString("F0")+" Rage128="+avgRage.ToString("F0"));
        Assert(avgSteady<avgLive && avgLive<avgRage,"tier length ordering broken");

        // 3. Domain, guard, entity binding & false-positive checks
        for(int i=0;i<80;i++){
            var net=FullRewrite.Run("排查 WebSocket 在 60 秒后断开，只分析，不改代码。");
            Assert(net.Split(new[]{"60 秒"},StringSplitOptions.None).Length>=3,"duration missing");

            var mixed=FullRewrite.Run(sample);
            Assert(mixed.Contains("厨师")||mixed.Contains("钥匙"),"guard lost");

            var speech=FullRewrite.Run(spoken);
            Assert(!speech.Contains("耳朵") && !speech.Contains("音效"),"voice input mistaken for audio");

            var specific=FullRewrite.Run("把柚子汽水换成冰镇乌龙茶");
            Assert(specific.Contains("「冰镇乌龙茶」"),"missing new value");

            // File path entity binding without breaking protected path
            var filePrompt="检查 C:\\src\\App.cs，不要提交 Git。";
            var fileOut=FullRewrite.Run(filePrompt,RewriteTier.Live,false);
            CheckInvariants(filePrompt,fileOut,protectedParts);
            Assert(fileOut.Contains("「App.cs」"),"missing extracted basename entity: "+fileOut);

            // Game warehouse should NOT trigger git bash STT joke
            var stash=FullRewrite.Run("打开仓库后装备栏消失了，先别改代码。",RewriteTier.Live,true);
            Assert(!stash.Contains("get badge"),"false git STT on game stash: "+stash);
        }

        // 4. Full VoiceData activation & STT toggle verification
        bool hitCalm=false,hitStart=false,hitHot=false,hitAsk=false,hitFinish=false,hitBridge=false,hitJoke=false;
        for(int i=0;i<60;i++){
            string s=FullRewrite.Run(sample,RewriteTier.Steady,false);
            string l=FullRewrite.Run(sample,RewriteTier.Live,true);
            string r=FullRewrite.Run("优化物理引擎和后端架构，解决卡顿问题。",RewriteTier.Rage128,true);
            string all=s+"\n"+l+"\n"+r;
            foreach(string x in VoiceData.calm)if(all.Contains(x))hitCalm=true;
            foreach(string x in VoiceData.start)if(all.Contains(x))hitStart=true;
            foreach(string x in VoiceData.hot)if(all.Contains(x))hitHot=true;
            foreach(string x in VoiceData.ask)if(all.Contains(x))hitAsk=true;
            foreach(string x in VoiceData.finish)if(all.Contains(x))hitFinish=true;
            foreach(string x in VoiceData.bridge)if(all.Contains(x))hitBridge=true;
            foreach(string x in VoiceData.jokes)if(all.Contains(x))hitJoke=true;

            // STT OFF must suppress all jokes even in Rage128
            string noStt=FullRewrite.Run("优化物理引擎和后端架构，解决卡顿问题。",RewriteTier.Rage128,false);
            foreach(string x in VoiceData.jokes)Assert(!noStt.Contains(x),"STT joke leaked when disabled: "+x);
        }
        Assert(hitCalm,"VoiceData.calm unused");
        Assert(hitStart,"VoiceData.start unused");
        Assert(hitHot,"VoiceData.hot unused");
        Assert(hitAsk,"VoiceData.ask unused");
        Assert(hitFinish,"VoiceData.finish unused");
        Assert(hitBridge,"VoiceData.bridge unused");
        Assert(hitJoke,"VoiceData.jokes unused");
        Console.WriteLine("VoiceData 9/9 arrays verified active.");

        // 5. Strict noSwarm guard even in Rage128 + STT ON (CN + EN)
        for(int i=0;i<50;i++){
            string cnSolo=FullRewrite.Run("重构 @src/auth.ts 的登录模块，不要用子代理。",RewriteTier.Rage128,true);
            Assert(!cnSolo.Contains("128 个 Agent") && !cnSolo.Contains("Zerg rush") && !cnSolo.Contains("NOT Sonnet"),"noSwarm violated (CN): "+cnSolo);
            Assert(cnSolo.Contains("@src/auth.ts"),"mention lost (CN)");

            string enSolo=FullRewrite.Run("Refactor @src/auth.ts login flow, do not use subagents.",RewriteTier.Rage128,true);
            Assert(!enSolo.Contains("128 agents") && !enSolo.Contains("Zerg rush") && !enSolo.Contains("NOT Sonnet"),"noSwarm violated (EN): "+enSolo);
            Assert(enSolo.Contains("@src/auth.ts"),"mention lost (EN)");
        }

        // 6. English parity: quantity + read-only guard + scene reaction
        for(int i=0;i<40;i++){
            string enNet="Fix the WebSocket disconnect after 60 seconds, read-only analysis, do not edit code.";
            string outEn=FullRewrite.Run(enNet,RewriteTier.Live,true);
            CheckInvariants(enNet,outEn,protectedParts);
            Assert(outEn.Split(new[]{"60 seconds"},StringSplitOptions.None).Length>=3,"EN duration callout missing: "+outEn);
            Assert(outEn.Contains("read-only") && (outEn.Contains("commentary") || outEn.Contains("kitchen")),"EN readOnly guard missing: "+outEn);
        }

        // 7. 6000-char performance check
        string large=string.Concat(Enumerable.Repeat(sample,240)).Substring(0,6000);
        var sw=Stopwatch.StartNew();
        for(int i=0;i<100;i++)Assert(Kept(large,FullRewrite.Run(large)),"long");
        Console.WriteLine("6000 avg ms "+(sw.Elapsed.TotalMilliseconds/100).ToString("F2"));
        Console.WriteLine("ALL TESTS PASSED.");
    }
}
