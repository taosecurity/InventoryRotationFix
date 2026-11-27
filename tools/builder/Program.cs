// Builds InventoryRotationFix.esm: one GMST, fMinRotateRads = 0.
//   dotnet run -c Release -- <Starfield Data folder> <output folder>
// Data is only read (Starfield.esm, to check the setting is not already a record there).
//
// Why: inventory item rotation (Starfield 1.16.244) drops any per-frame rotation step smaller
// than fMinRotateRads (code default 0.01 rad). The step is mouse movement x frame time, so at
// higher frame rates every step falls under the cutoff and items stop rotating. The character
// preview (spacesuit pieces) has no such cutoff. Starfield.esm has no fMinRotateRads record;
// the game matches GMST records to its built-in settings by EditorID.
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Starfield;

if (args.Length != 2)
{
    Console.Error.WriteLine("usage: builder <Data folder> <output folder>");
    return 2;
}
var dataFolder = args[0];
var outFolder = args[1];

const string PluginName = "InventoryRotationFix.esm";
const string SettingName = "fMinRotateRads";
const float MinRotateRads = 0f;

var release = StarfieldRelease.Starfield;
using var starfield = StarfieldMod.Create(release).FromPath(Path.Combine(dataFolder, "Starfield.esm")).WithLoadOrderFromHeaderMasters().WithDataFolder(dataFolder).Construct();
if (starfield.GameSettings.Any(g => g.EditorID == SettingName))
    throw new InvalidOperationException($"Starfield.esm now has a {SettingName} record; override it instead of adding a new one.");
// Match the form version of vanilla GMSTs (Mutagen defaults lower).
var formVersion = starfield.GameSettings.First().FormVersion;

var mod = new StarfieldMod(ModKey.FromFileName(PluginName), release);
mod.ModHeader.Flags |= StarfieldModHeader.HeaderFlag.Master | StarfieldModHeader.HeaderFlag.Light;
// CNAM and INCC are required header fields (xEdit flags their absence).
mod.ModHeader.Author = "taosecurity";
mod.ModHeader.InteriorCellCount = 0;
mod.ModHeader.FormVersion = formVersion;

var setting = new GameSettingFloat(mod.GetNextFormKey(), release)
{
    EditorID = SettingName,
    Data = MinRotateRads,
    FormVersion = formVersion,
};
mod.GameSettings.Add(setting);

Directory.CreateDirectory(outFolder);
var outPath = Path.Combine(outFolder, PluginName);
// No record needs a master, but list Starfield.esm so the plugin always loads after it
// (xEdit's check also fails on a Starfield plugin with no masters).
mod.BeginWrite
    .ToPath(outPath)
    .WithLoadOrder(starfield.ModKey, mod.ModKey)
    .WithDataFolder(dataFolder)
    .WithExplicitOverridingMasterList(starfield.ModKey)
    .Write();
Console.WriteLine($"wrote {outPath}: {SettingName} = {MinRotateRads} ({setting.FormKey})");
return 0;
