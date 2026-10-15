namespace Anjico.Caatinga {
 public static class CaatingaCampaign {
  public static readonly string[] Scenes={"Caatinga_TrilhaDoAnjico","Caatinga_NoiteDosEncantos","Caatinga_CavernaDoEco","Caatinga_FortalezaDoMandacaru","Caatinga_ChuvaNoSertao","Caatinga_SertaoRenascido"};
  public static readonly string[] Titles={"TRILHA DO ANJICO","NOITE DOS ENCANTOS","CAVERNA DO ECO","FORTALEZA DO MANDACARU","CHUVA NO SERTÃO","SERTÃO RENASCIDO"};
  public static int Index(string scene){int i=System.Array.IndexOf(Scenes,scene);return i<0?0:i;}public static string Title(string scene)=>scene==CaatingaProgress.Fox?"TOCA DA RAPOSA":scene==CaatingaProgress.Angico?"BATALHA DE ANGICO":Titles[Index(scene)];
 }
}
