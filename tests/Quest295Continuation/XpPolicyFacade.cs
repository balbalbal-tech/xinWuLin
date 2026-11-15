global using System;
global using System.IO;
global using System.Linq;
global using System.Collections.Generic;
// Explicit outer policy facade. This is not a test of the whole StarterStory policy graph.
namespace Jianxia2.BusinessHost.StarterStory {
internal static class StarterStoryPolicy {
 internal const long ExperienceCap=2_000_000_000;
 internal static long AwardExperience(long before,int requested){if(before is <0 or >ExperienceCap||requested!=20)throw new InvalidDataException("pure XP boundary");return Math.Min(ExperienceCap,checked(before+requested));}
}}
