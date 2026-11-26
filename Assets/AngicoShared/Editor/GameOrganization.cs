using System;using System.IO;using System.IO.Compression;using System.Linq;using System.Collections.Generic;using System.Text;using System.Text.RegularExpressions;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.SceneManagement;using Object=UnityEngine.Object;
[InitializeOnLoad]public static class GameOrganization {
 const string Root="Assets/AngicoShared/",SceneRoot="Assets/Angico/Scenes/";static Dictionary<string,string> moves=new Dictionary<string,string>();
 static readonly Dictionary<string,string> Folders=new Dictionary<string,string>{{"Assets/CaatingaLevel/Scenes/",SceneRoot+"Plataforma/"},{"Assets/SertaoPixel/Scenes/",SceneRoot+"Pixel/"},{"Assets/SertaoExploravelV2/Scenes/",SceneRoot+"3D/"},{"Assets/SertaoExploravel/Scenes/",SceneRoot+"3D/Prototipos/"},{"Assets/Angico25D/Scenes/",SceneRoot+"3D/Prototipos/"}};
 static readonly string[] Owned={"Assets/AngicoShared/","Assets/CaatingaLevel/","Assets/SertaoPixel/","Assets/SertaoExploravelV2/","Assets/SertaoExploravel/","Assets/Angico25D/","Assets/ComparacaoLowPoly/"};
 static GameOrganization(){EditorApplication.update+=()=>{if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)return;string action=File.Exists(Root+"OrganizeGame.txt")?"OrganizeGame":File.Exists(Root+"CleanGame.txt")?"CleanGame":File.Exists(Root+"FinalizeOrganization.txt")?"FinalizeOrganization":null;if(action==null)return;File.Delete(Root+action+".txt");try{if(action=="OrganizeGame")Organize();else if(action=="FinalizeOrganization")FinalizeOrganization();else Clean();}catch(Exception e){File.WriteAllText(Root+action+"Report.txt","FAIL "+e);Debug.LogException(e);}};}
 static bool Backup(string p)=>Regex.IsMatch(Path.GetFileName(p),@"^(Backup[ _]|Antes)",RegexOptions.IgnoreCase);
 static void EnsureFolder(string path){if(AssetDatabase.IsValidFolder(path))return;var parent=Path.GetDirectoryName(path).Replace('\\','/');EnsureFolder(parent);AssetDatabase.CreateFolder(parent,Path.GetFileName(path));}
 static string Map(string path){if(string.IsNullOrEmpty(path))return path;if(moves.TryGetValue(path,out var exact))return exact;if(path=="Assets/SertaoPixel/Scenes/Angico_Abertura.unity")return SceneRoot+"Comum/Angico_Abertura.unity";foreach(var pair in Folders){if(path.StartsWith(pair.Key))return pair.Value+path.Substring(pair.Key.Length);if(path==pair.Key.TrimEnd('/'))return pair.Value.TrimEnd('/');}if(path=="Assets/SertaoExploravelV2/DoisMundos/EcosDoUmbuzeiro.unity"||path=="Assets/ComparacaoLowPoly/ComparacaoJogavel.unity")return SceneRoot+"3D/Prototipos/"+Path.GetFileName(path);return path;}
 static bool PatchObject(Object obj){if(!obj||obj is Component&&!(obj is MonoBehaviour)||obj is MonoScript||obj is Texture||obj is Material||obj is Mesh)return false;bool changed=false;try{var so=new SerializedObject(obj);var p=so.GetIterator();while(p.Next(true)){if(p.propertyType!=SerializedPropertyType.String||p.name=="m_Name")continue;var value=p.stringValue;var replacement=Map(value);if(replacement!=value){p.stringValue=replacement;changed=true;}}if(changed){so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(obj);}}catch{}return changed;}
 static void RewriteSources(){
  foreach(var path in AssetDatabase.GetAllAssetPaths().Where(p=>p.EndsWith(".cs")&&Owned.Any(r=>p.StartsWith(r))&&Path.GetFileName(p)!="GameOrganization.cs")){
   string text=File.ReadAllText(path),changed=text;
   // Resolve constructed paths without changing art or model root directories.
   foreach(Match constant in Regex.Matches(text,@"(?:const|static readonly)\s+string\s+(\w+)\s*=\s*""(Assets/[^""\r\n]+)""")){
    string variable=constant.Groups[1].Value,prefix=constant.Groups[2].Value;
    changed=Regex.Replace(changed,@"\b"+Regex.Escape(variable)+@"\s*\+\s*""([^""\r\n]*)""",m=>{string expanded=prefix+m.Groups[1].Value,mapped=Map(expanded);return mapped!=expanded?"\""+mapped+"\"":m.Value;});
   }
   foreach(var pair in moves.OrderByDescending(k=>k.Key.Length))changed=changed.Replace(pair.Key,pair.Value);
   foreach(var pair in Folders)changed=changed.Replace(pair.Key,pair.Value);
   changed=Regex.Replace(changed,"\"(Assets/[^\"\r\n]+)\"",m=>"\""+Map(m.Groups[1].Value)+"\"");
   if(changed!=text)File.WriteAllText(path,changed,new UTF8Encoding(false));
  }
 }
 [MenuItem("Angico/Manutenção/Organizar cenas dos três mundos")]
 static void Organize(){
  if(Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))throw new Exception("Salve a cena aberta antes de organizar");var setup=EditorSceneManager.GetSceneManagerSetup();moves=new Dictionary<string,string>();string report="";
  var scenePaths=AssetDatabase.GetAllAssetPaths().Where(p=>p.EndsWith(".unity")&&!Backup(p)&&(Folders.Keys.Any(k=>p.StartsWith(k))||p=="Assets/SertaoExploravelV2/DoisMundos/EcosDoUmbuzeiro.unity"||p=="Assets/ComparacaoLowPoly/ComparacaoJogavel.unity")).ToArray();
  foreach(var path in scenePaths){string destination=Path.GetFileName(path)=="Angico_Abertura.unity"?SceneRoot+"Comum/Angico_Abertura.unity":Map(path);if(destination==path)continue;moves[path]=destination;}
  var guids=moves.ToDictionary(k=>k.Value,k=>AssetDatabase.AssetPathToGUID(k.Key));
  foreach(var pair in moves){EnsureFolder(Path.GetDirectoryName(pair.Value).Replace('\\','/'));var error=AssetDatabase.MoveAsset(pair.Key,pair.Value);if(!string.IsNullOrEmpty(error))throw new Exception(error);report+="MOVED "+pair.Key+" -> "+pair.Value+"\n";}
  foreach(var pair in guids)if(AssetDatabase.AssetPathToGUID(pair.Key)!=pair.Value)throw new Exception("GUID alterado: "+pair.Key);
  var restored=setup.Select(s=>new SceneSetup{path=Map(s.path),isLoaded=s.isLoaded,isActive=s.isActive}).ToArray();
  try{
   foreach(var path in AssetDatabase.FindAssets("t:Scene",new[]{SceneRoot.TrimEnd('/')}).Select(AssetDatabase.GUIDToAssetPath)){
    var scene=EditorSceneManager.OpenScene(path);int patched=0;foreach(var component in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Component>(true)))if(component&&PatchObject(component))patched++;
    int missing=scene.GetRootGameObjects().Sum(g=>g.GetComponentsInChildren<MonoBehaviour>(true).Count(c=>c==null));if(missing>0)throw new Exception("Scripts ausentes: "+path+" • "+missing);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);report+="PASS scene "+scene.name+" • "+patched+" referências atualizadas • sem scripts ausentes\n";
   }
   EditorBuildSettings.scenes=EditorBuildSettings.scenes.Select(s=>new EditorBuildSettingsScene(Map(s.path),s.enabled)).ToArray();
   foreach(var path in AssetDatabase.GetAllAssetPaths().Where(p=>p.StartsWith("Assets/Settings/")&&p.EndsWith(".asset")))foreach(var asset in AssetDatabase.LoadAllAssetsAtPath(path))PatchObject(asset);
   foreach(var path in AssetDatabase.GetAllAssetPaths().Where(p=>Owned.Any(r=>p.StartsWith(r))&&(p.EndsWith(".prefab")||p.EndsWith(".asset"))))foreach(var asset in AssetDatabase.LoadAllAssetsAtPath(path))PatchObject(asset);
   RewriteSources();foreach(var folder in Folders.Keys.Select(p=>p.TrimEnd('/')))if(AssetDatabase.IsValidFolder(folder)&&!Directory.EnumerateFileSystemEntries(folder).Any())AssetDatabase.DeleteAsset(folder);AssetDatabase.SaveAssets();
   foreach(var scene in EditorBuildSettings.scenes)if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path))throw new Exception("Cena de build ausente: "+scene.path);
   var saved=PlayerPrefs.GetString("Angico.EchoScene","");if(Map(saved)!=saved){PlayerPrefs.SetString("Angico.EchoScene",Map(saved));PlayerPrefs.Save();}
   Directory.CreateDirectory("Documentation");File.WriteAllText("Documentation/CENAS.md","# Cenas do jogo\n\nTodas as cenas autorais estão em Assets/Angico/Scenes.\n\n- Comum: abertura e entrada unificada.\n- Pixel: mundo de exploração em pixel art.\n- Plataforma: campanha 2D e seus menus legados.\n- 3D: jornada do sertão e dos Ecos.\n- 3D/Prototipos: testes históricos preservados.\n\nAbra Angico_Abertura para iniciar a experiência completa. Os nomes das cenas e seus GUIDs foram preservados. As demonstrações dos fornecedores continuam nas pastas originais dos pacotes.\n");
   report+="PASS "+moves.Count+" cenas movidas sem alterar GUIDs; build com "+EditorBuildSettings.scenes.Count(s=>s.enabled)+" cenas habilitadas\n";File.WriteAllText(Root+"OrganizeGameReport.txt",DateTime.Now+"\n"+report);
  }finally{EditorSceneManager.RestoreSceneManagerSetup(restored);AssetDatabase.Refresh();}
 }
 static void FinalizeOrganization(){
  RewriteSources();
  var paths=AssetDatabase.FindAssets("t:Scene",new[]{SceneRoot.TrimEnd('/')}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>!p.Contains("/Prototipos/")).OrderBy(p=>Path.GetFileName(p)=="Angico_Abertura.unity"?0:Path.GetFileName(p)=="Angico_Mundo1_PixelRPG.unity"?1:2).ThenBy(p=>p).ToArray();
  if(paths.Length!=18)throw new Exception("Esperadas 18 cenas de jogo, encontradas "+paths.Length);
  var scenes=paths.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();EditorBuildSettings.scenes=scenes;
  var flags=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;var type=typeof(EditorBuildSettings);var global=type.GetProperty("globalScenes",flags);if(global!=null&&global.CanWrite)global.SetValue(null,scenes);else{var set=type.GetMethod("SetEditorBuildSettingsSceneIgnoreProfile",flags);if(set!=null)set.Invoke(null,new object[]{scenes});}
  foreach(var profile in AssetDatabase.FindAssets("",new[]{"Assets/Settings/Build Profiles"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.EndsWith(".asset"))){var obj=AssetDatabase.LoadMainAssetAtPath(profile);var so=new SerializedObject(obj);var list=so.FindProperty("m_Scenes");if(list==null||!list.isArray)continue;list.arraySize=scenes.Length;for(int i=0;i<scenes.Length;i++){var element=list.GetArrayElementAtIndex(i);element.FindPropertyRelative("m_path").stringValue=scenes[i].path;element.FindPropertyRelative("m_enabled").boolValue=true;}so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(obj);}
  AssetDatabase.SaveAssets();Directory.CreateDirectory("Documentation/Verification");File.WriteAllText("Documentation/Verification/BuildScenes.txt","PASS 18 cenas habilitadas na lista compartilhada e nos perfis de build\n"+string.Join("\n",paths));AssetDatabase.Refresh();
 }
 [MenuItem("Angico/Manutenção/Limpar arquivos temporários verificados")]
 static void Clean(){
  if(Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))throw new Exception("Salve a cena aberta antes da limpeza");
  var paths=AssetDatabase.GetAllAssetPaths();var roots=paths.Where(p=>p.EndsWith(".unity")&&p.StartsWith(SceneRoot)||p.Contains("/Resources/")&&!AssetDatabase.IsValidFolder(p)).ToArray();var dependencies=new HashSet<string>(AssetDatabase.GetDependencies(roots,true));
  var candidates=paths.Where(p=>Owned.Any(r=>p.StartsWith(r))&&!AssetDatabase.IsValidFolder(p)&&!dependencies.Contains(p)).Where(p=>Backup(p)&&p.EndsWith(".unity")||p.StartsWith(Root+"QA/")||p.EndsWith(".txt")&&Regex.IsMatch(Path.GetFileName(p),@"(Report|Progress|Audit|Probe)",RegexOptions.IgnoreCase)||p.EndsWith(".cs")&&p.Contains("/Editor/")&&Regex.IsMatch(Path.GetFileNameWithoutExtension(p),@"(Check|Verification|Validation|Audit|Probe|Report)$")&&Path.GetFileName(p)!="GamePolishCheck.cs").ToHashSet();
  // Keep helpers referenced by maintenance tools outside the temporary set.
  bool changed;do{changed=false;var remaining=paths.Where(p=>p.EndsWith(".cs")&&!candidates.Contains(p)).ToArray();string references=string.Join("\n",remaining.Where(File.Exists).Select(File.ReadAllText));foreach(var candidate in candidates.Where(p=>p.EndsWith(".cs")).ToArray()){string type=Path.GetFileNameWithoutExtension(candidate);if(Regex.IsMatch(references,@"\b"+Regex.Escape(type)+@"\b")){candidates.Remove(candidate);changed=true;}}}while(changed);
  var loaded=new HashSet<string>(Enumerable.Range(0,SceneManager.sceneCount).Select(i=>SceneManager.GetSceneAt(i).path));candidates.RemoveWhere(p=>loaded.Contains(p));
  Directory.CreateDirectory("Archive");string archive="Archive/Angico_Temporarios_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+".zip";int entries=0;
  using(var zip=new ZipArchive(File.Create(archive),ZipArchiveMode.Create)){foreach(var p in candidates.OrderBy(p=>p))foreach(var file in new[]{p,p+".meta"})if(File.Exists(file)){var entry=zip.CreateEntry(file,System.IO.Compression.CompressionLevel.Optimal);using(var source=File.OpenRead(file))using(var target=entry.Open())source.CopyTo(target);entries++;}}
  using(var zip=ZipFile.OpenRead(archive)){if(zip.Entries.Count!=entries)throw new Exception("Falha ao verificar arquivo de segurança");foreach(var entry in zip.Entries){if(entry.Length!=new FileInfo(entry.FullName).Length)throw new Exception("Tamanho diferente na cópia: "+entry.FullName);using(var check=entry.Open())check.CopyTo(Stream.Null);}}
  Directory.CreateDirectory("Documentation/Verification");foreach(var name in new[]{"GamePolishSetupReport.txt","OrganizeGameReport.txt"})if(File.Exists(Root+name))File.Copy(Root+name,"Documentation/Verification/"+name,true);var removed=new List<string>();foreach(var p in candidates.OrderBy(p=>p))if(AssetDatabase.DeleteAsset(p))removed.Add(p);else throw new Exception("Não foi possível remover "+p);
  AssetDatabase.SaveAssets();if(File.Exists(".gitignore")&&!File.ReadAllText(".gitignore").Contains("/Archive/"))File.AppendAllText(".gitignore","\n# Arquivos locais de segurança da manutenção\n/Archive/\n");Directory.CreateDirectory("Documentation");File.WriteAllText("Documentation/LIMPEZA.md","# Limpeza verificada\n\nCópia de segurança: "+archive+"\n\n"+removed.Count+" arquivos temporários removidos de Assets, com seus metadados. Dependências das cenas e de Resources foram preservadas.\n\n"+string.Join("\n",removed.Select(p=>"- "+p)));File.WriteAllText(Root+"CleanGameReport.txt","PASS "+removed.Count+" arquivos temporários removidos\nARCHIVE "+archive+"\n");AssetDatabase.Refresh();
 }
}
