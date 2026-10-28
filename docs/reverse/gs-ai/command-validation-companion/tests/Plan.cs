// Source-path scripts are prepared independently of running the recovered code.
// Every native/storage operation must match the next expected step exactly.
static class Plan
{
    static int Scale(int x){uint bits=unchecked((uint)x);bits=unchecked(bits+bits+bits);bits<<=5;return unchecked((int)bits)>>10;}
    public static void Build(Script s,Spec c)
    {
        var related=new Actor(s,"R");var target=new Actor(s,"T");var skill=new SkillManager(s);var native=new Native(s);
        void A(int offset,int value)=>s.E($"A.R32+{offset:x}",value);
        void Query(int id,int value){s.E("Root.Skill",skill);s.E($"Skill.Query({id})",value);}
        A(0x140,c.FirstAction);if(c.Path=="first-action")return;
        A(0x140,c.SecondAction);if(c.Path=="second-action"||c.Path=="early-command")return;
        s.E("A.R8+1360",c.Byte1360);
        if(c.Path=="masked")
        {
            A(0x138,c.MaskFlags);
            if(c.MaskFlags!=0)
            {
                s.E("Resolve(A)",c.MaskRelated==0?null:related);
                if(c.MaskRelated!=0){s.E("Root.Message@ae100",s.Token("Message"));s.E("Notify(R,3)");}
            }
            return;
        }
        A(0x138,c.CommonFlags);
        if(c.CommonFlags!=0)
        {
            s.E("Resolve(A)",c.CommonRelated==0?null:related);
            if(c.CommonRelated!=0)s.E("R.R32+8720c",c.RelatedFlags);
        }
        if(c.Path=="related-mask")return;
        A(0x460,c.A8Mode2);if(c.Path=="a8-mode2")return;
        A(0x4c4,c.C1);if(c.Path=="c1-mask")return;
        A(0x460,c.A8Mode1);if(c.Path=="a8-mode1")return;
        A(0x460,c.A8Mode3);if(c.Path=="a8-mode3")return;
        A(0x140,c.Action20);if(c.Path=="action20")return;
        A(0x140,c.Action23);if(c.Path=="action23")return;
        if(c.Path=="default")return;
        if(c.Command==6||c.Command==7)
        {
            A(0x140,c.QueueAction);if(c.Path=="queue-action")return;
            s.E("A.Q@144c",new QueueImage(s));s.E("Q.R8+78",c.Count);return;
        }
        if(c.Command==2)
        {
            A(0x15c,c.KindFirst);if(c.Path=="move-kind3")return;
            s.E("A.R16+1388",c.ActualId);Query(c.ActualId,c.ActualType);
            if(c.ActualType==14)
            {
                A(0x140,c.MoveAction15);if(c.Path=="move-action15")return;
                A(0x140,c.MoveAction14);if(c.Path=="move-action14")return;
                A(0x140,c.MoveAction16);if(c.Path=="move-action16")return;
            }
            A(0x460,c.MoveAttribute);if(c.Path=="move-attribute")return;
            A(0x1448,c.MoveFlags);if(c.Path=="move-flags")return;
            A(0x15c,c.KindSecond);if(c.Path=="move-done")return;
            A(0x74,c.WorldFirst);if(c.Path=="move-world-negative")return;
            s.E("Root.GateWorld",new Worlds(s));A(0x74,c.WorldSecond);
            s.E($"Worlds@{(long)c.WorldSecond*0xc70}",new World(s));s.E("World.R32+10",c.WorldActual);return;
        }
        if(c.Command!=3)throw new Exception("Missing manual source path "+c.Name);
        A(0x460,c.SkillAttribute);
        if(c.SkillAttribute==0)
        {
            A(0x1448,c.SkillFlags);
            if(c.SkillFlags==0){s.E("A.R16+1388",c.ActualId);Query(c.ActualId,c.ActualType);}
        }
        if(c.SkillAttribute!=0||c.SkillFlags!=0||c.ActualType==14)Query(c.Payload3&0xffff,c.SelectedType);
        if(c.Path=="skill-selected20")return;
        Query(c.Payload3&0xffff,c.TargetType);
        if(c.TargetType==14)
        {
            A(0x7c,2);A(0x74,1);s.E("Root.Region@3420",new RegionManager(s));
            s.E($"Region.Find(1,2,{unchecked((uint)c.Payload2)})",c.TargetIndex);
            if(c.Path=="skill-index")return;
            s.E("Root.ActorPool",new Pool(s));s.E("Pool.Capacity",c.PoolCapacity);
            if(c.Path=="skill-pool-capacity")return;
            s.E("Pool.Array",new ArrayImage(s));s.E($"Array.Actor@{(long)c.TargetIndex*8}",c.Path=="skill-pool-null"?null:target);
            if(c.Path=="skill-pool-null")return;
            s.E("T.R32+1380",901);s.E("Root.Template",new TemplateManager(s));s.E("Template.Lookup(901)",new TemplateImage(s));
            s.E("Template.R8+44",c.TemplateByte);if(c.Path=="skill-template")return;
            s.E("T.R32+90",1024);s.E("T.R32+8c",2048);s.E("T.R32+84",3);s.E("T.R32+80",2);s.E("T.R32+7c",c.PositionRegion);
            s.E("Root.PositionWorld",new Worlds(s));s.E("T.R32+74",1);s.E("Worlds@3184",new World(s));
            int x=0,y=0;
            if(c.PositionRegion>=0)
            {
                s.E("World.R32+28",1);s.E("World.Regions",new Regions(s,"XR"));s.E("XR@0",new Region(s,"X"));s.E("X.R32+168",1000);
                s.E("World.Regions",new Regions(s,"YR"));s.E("YR@0",new Region(s,"Y"));s.E("Y.R32+16c",2000);x=1066;y=2097;
            }
            s.E("Memory.R8(T,+94)",(sbyte)-128);s.E("DirX(-128,64)",c.DirectionX);
            s.E("Memory.R8(T,+94)",(sbyte)127);s.E("DirY(127,64)",c.DirectionY);
            s.E($"Navigate(A,+118,{unchecked(x-Scale(c.DirectionX))},{unchecked(y-Scale(c.DirectionY))},1)",c.Navigation);
            if(c.Path=="skill-navigation")return;
        }
        Query(c.Payload3&0xffff,c.FinalType);
        if(c.FinalType==50)
        {
            s.E("Resolve(A)",c.Path=="skill50-null"?null:related);if(c.Path=="skill50-null")return;
            s.E("R.R32+2fc",c.NotifyIndexFirst);if(c.Path=="skill50-negative")return;
            s.E("Dispatcher",s.Token("Dispatcher"));s.E($"Invoke(14,@1387660,R,{c.Payload3&0xffff},0,null,0)");
            s.E("R.R32+2fc",c.NotifyIndexSecond);s.E("Root.Sender@2950",native);s.E($"Send({c.NotifyIndexSecond},32,0)");
        }
    }
}
