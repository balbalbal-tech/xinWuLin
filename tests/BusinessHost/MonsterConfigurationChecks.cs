using Jianxia2.BusinessHost.MonsterConfiguration;
using System.Text;

internal static class MonsterConfigurationChecks
{
    // repositoryRoot points to xinWuLin. These tests execute only our managed parser.
    public static int Run(string repositoryRoot)
    {
        int count=0;
        void Check(bool ok,string label){count++;if(!ok)throw new Exception("monster_configuration:"+label);}
        void Throws<T>(Action action,string label) where T:Exception
        {
            count++;try{action();}catch(T){return;}throw new Exception("monster_configuration_missing_exception:"+label);
        }
        var root=Path.Combine(repositoryRoot,"server-business","Online","MonsterConfiguration","Sources");
        var catalog=WantedKillerCatalog.Load(root);
        Check(catalog.Templates.Count==36,"template_count");
        Check(catalog.Positions.Count==329,"position_count");
        Check(catalog.Triggers.Count==44,"trigger_count");
        foreach(var (input,expected) in new[]{(-1,10),(9,10),(10,10),(19,10),(20,20),(69,60),(70,70),(71,70),(int.MaxValue,70)})
            Check(WantedKillerCatalog.SelectLevelBucket(input)==expected,"bucket_"+input);
        Check(catalog.EligibleTemplates(70).Select(x=>x.KillerId).SequenceEqual(new[]{1036,1037,1038,1039}),"level70_ids");
        Check(catalog.EligibleTemplates(70).Select(x=>x.TemplateName).SequenceEqual(new[]{"杀手70","杀手71","杀手72","杀手73"}),"level70_names");
        Check(catalog.EligibleTemplates(99).SequenceEqual(catalog.EligibleTemplates(70)),"level_cap");
        Check(catalog.EligiblePositions(70).Length==329,"all_lower_level_positions_included");
        Check(catalog.EligiblePositions(10).Length==0,"no_fabricated_low_level_position");
        Check(catalog.EligiblePositions(69).All(x=>x.LevelBucket<=60),"position_threshold");
        var selection=catalog.ResolveSelection(70,1036,1001);
        Check(selection.Template.SourceLine==27&&selection.Position.SourceLine==3,"source_lines");
        Check(selection.Position.MapId==204&&selection.Position.RawWorldX==1453&&selection.Position.RawWorldY==3468,"raw_spawn_coordinates");
        Check(selection.Position.RawMapX==181&&selection.Position.RawMapY==216,"raw_display_coordinates");
        Check(selection.Trigger.MapId==204,"trigger_map_join");
        Check(selection.RawArgument6==-1&&selection.RawArgument7==1&&selection.RawArgument8==1&&selection.RawArgument9==450,"raw_spawn_tail");
        Check(!catalog.CanCreateCombatActor&&WantedKillerCatalog.MissingCombatEvidence.Count==5,"unknown_is_not_default");
        Throws<InvalidOperationException>(catalog.RequireCombatEvidence,"combat_blocked");
        Throws<InvalidDataException>(()=>catalog.ResolveSelection(70,1042,1001),"ineligible_template");
        Throws<InvalidDataException>(()=>catalog.ResolveSelection(10,1000,1001),"ineligible_position");
        Throws<InvalidDataException>(()=>catalog.ResolveSelection(70,1036,9999),"unknown_position");
        // Return values cannot mutate the source catalog.
        var exposed=catalog.EligibleTemplates(70);exposed[0]=exposed[0] with{TemplateName="NEW negative fixture"};
        Check(catalog.EligibleTemplates(70)[0].TemplateName=="杀手70","immutable_catalog");
        var gbk=Encoding.GetEncoding(936);
        string m=gbk.GetString(File.ReadAllBytes(Path.Combine(root,"killer_mode.txt")));
        string p=gbk.GetString(File.ReadAllBytes(Path.Combine(root,"killer_pos.txt")));
        string t=gbk.GetString(File.ReadAllBytes(Path.Combine(root,"pos_trigger_id.txt")));
        Throws<InvalidDataException>(()=>WantedKillerCatalog.Parse(m+"\r\n10\t1000\tNEW duplicate",p,t),"duplicate_template");
        Throws<InvalidDataException>(()=>WantedKillerCatalog.Parse(m,p+"\r\n20\t1001\tNEW\t204\t1\t1\t1\t1",t),"duplicate_position");
        Throws<InvalidDataException>(()=>WantedKillerCatalog.Parse(m,p,t+"\r\n204\t1999\t999\tNEW"),"duplicate_map");
        Throws<InvalidDataException>(()=>WantedKillerCatalog.Parse(m.Replace("KillerID","Id"),p,t),"header");
        Throws<InvalidDataException>(()=>WantedKillerCatalog.Parse(m.Replace("1000","-1"),p,t),"negative_id");
        Throws<InvalidDataException>(()=>WantedKillerCatalog.Parse(m,p.Replace("\t204\t","\t9999\t"),t),"missing_map_reference");
        Throws<InvalidDataException>(()=>WantedKillerCatalog.Parse(m+"\r\n10\t9999",p,t),"column_count");
        var temporary=Path.Combine(Path.GetTempPath(),"killer-config-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporary);
        try
        {
            foreach(var file in Directory.EnumerateFiles(root))File.Copy(file,Path.Combine(temporary,Path.GetFileName(file)));
            File.AppendAllText(Path.Combine(temporary,"killer_mode.txt")," ");
            Throws<InvalidDataException>(()=>WantedKillerCatalog.Load(temporary),"tampered_source_rejected");
            File.WriteAllBytes(Path.Combine(temporary,"killer_mode.txt"),new byte[128*1024]);
            Throws<InvalidDataException>(()=>WantedKillerCatalog.Load(temporary),"exact_read_limit_still_requires_source_identity");
            File.WriteAllBytes(Path.Combine(temporary,"killer_mode.txt"),new byte[128*1024+1]);
            Throws<InvalidDataException>(()=>WantedKillerCatalog.Load(temporary),"one_byte_over_read_limit_rejected");
        }
        finally{Directory.Delete(temporary,true);}
        return count;
    }
}
