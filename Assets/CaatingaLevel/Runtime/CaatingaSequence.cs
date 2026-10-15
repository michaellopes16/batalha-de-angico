using UnityEngine;
namespace Anjico.Caatinga
{
 public sealed class CaatingaSequence:MonoBehaviour
 {
  public string clue="LUA → ESTRELA → SOL";public CaatingaLevel level;public Transform gate;public int[] order={0,1,2};public CaatingaRuneNode[] nodes;public int LastInteractionFrame{get;private set;}=-1;public int Progress{get;private set;}public bool Solved{get;private set;}Vector3 closed;
  void Awake(){closed=gate.position;}
  public void Press(int symbol)
  {
   if(Solved||level.Finished)return;LastInteractionFrame=Time.frameCount;
   if(symbol!=order[Progress]){Progress=0;foreach(var n in nodes)n.Light(false);level.Show("A SEQUÊNCIA SE DESFEZ\nLeia a pista e comece novamente: "+clue,3);return;}
   Progress++;foreach(var n in nodes)if(n.symbol==symbol)n.Light(true);if(level.audio)level.audio.Collect(false);
   if(Progress==order.Length){Solved=true;gate.GetComponent<Collider2D>().enabled=false;level.Show("PASSAGEM ABERTA\nOs três símbolos acenderam na ordem correta!",3);}else level.Show("SÍMBOLO CERTO • "+Progress+" / "+order.Length,1.3f);
  }
  void Update(){if(Solved)gate.position=Vector3.MoveTowards(gate.position,closed+Vector3.up*11,Time.deltaTime*9);}
 }
}

