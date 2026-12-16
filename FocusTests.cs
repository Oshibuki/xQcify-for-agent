using System;
using System.Text;
using System.Windows.Automation;

class FocusTests {
    static void Check(bool ok,string name){
        if(!ok)throw new Exception(name);
    }
    static void Main(){
        string text=new string('a',79)+"🚀"+new string('长',6000);
        var result=new StringBuilder();
        int calls=0;
        bool ok=Overlay.InsertAsync(text,()=>true,()=>true,keys=>{
            if(calls++==0)return keys.Length==4 && keys[1].key==65;
            Check(keys.Length<=160 && !char.IsHighSurrogate((char)keys[keys.Length-1].scan),"split surrogate");
            for(int i=0;i<keys.Length;i+=2)result.Append((char)keys[i].scan);
            return true;
        }).GetAwaiter().GetResult();
        Check(ok && result.ToString()==text,"long input");
        foreach(int stop in new[]{0,1,2,4}){
            for(int mode=0;mode<4;mode++){
                calls=0;
                bool foreground=true;
                ok=Overlay.InsertAsync(text,()=>foreground && (mode!=0 || calls<stop),()=>{
                    if(calls<stop)return true;
                    if(mode==2)throw new ElementNotAvailableException();
                    if(mode==3)foreground=false;
                    return mode!=1;
                },keys=>{calls++;return true;}).GetAwaiter().GetResult();
                Check(!ok && calls==stop,"focus loss mode "+mode+" at "+stop);
            }
        }
        calls=0;
        ok=Overlay.InsertAsync(text,()=>true,()=>true,keys=>++calls<2).GetAwaiter().GetResult();
        Check(!ok && calls==2,"partial send");
        Console.WriteLine("Focus tests passed: long Unicode input, 16 focus interruptions, partial send.");
    }
}
