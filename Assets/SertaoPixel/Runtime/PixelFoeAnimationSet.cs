using UnityEngine;
namespace Angico.PixelWorld {
public sealed class PixelFoeAnimationSet:ScriptableObject {
 public Sprite[] humans,fauna;
 public Sprite Frame(int art,int direction,int frame,bool shooting){frame=Mathf.Clamp(frame,0,7);if(art>=16&&art<=18){int row=(art-16)*4+(shooting&&direction==2?3:direction==2?0:direction==0?1:2);int index=row*8+frame;return humans!=null&&index<humans.Length?humans[index]:null;}int animal=art==8?0:art==9?1:art==11?2:art==12?3:art==13?4:art==14?5:art==15?6:art==19?7:-1;return animal>=0&&fauna!=null&&animal*8+frame<fauna.Length?fauna[animal*8+frame]:null;}
}
public sealed class PixelAmbientAnimation:MonoBehaviour {
 public SertaoPixelWorld world;public SpriteRenderer visual;public int art=19;PixelFoeAnimationSet set;float height;
 void Start(){set=Resources.Load<PixelFoeAnimationSet>("PixelFoes/Animations");height=visual.bounds.size.y;}
 void Update(){if(!set||!world.Playing||JourneyInterface.Blocked||JourneyMetamorphosis.Active)return;var sprite=set.Frame(art,0,Mathf.FloorToInt(Time.time*5)%8,false);if(!sprite)return;visual.sprite=sprite;visual.transform.localScale=Vector3.one*(height/sprite.bounds.size.y);}
}
public sealed class PixelEnemyBolt:MonoBehaviour {
 public SertaoPixelWorld world;public Vector2 direction;public float speed=6.5f;public int damage=1;float age;
 void Update(){if(!world||!world.Playing||world.IsPaused||JourneyInterface.Blocked||JourneyMetamorphosis.Active)return;float step=speed*Time.deltaTime;var from=(Vector2)transform.position;var target=(Vector2)world.Player.position+Vector2.up*.35f;var end=from+direction*step;float along=Mathf.Clamp(Vector2.Dot(target-from,direction),0,step);if(Vector2.Distance(target,from+direction*along)<.32f){world.Damage(damage);Destroy(gameObject);return;}if(!world.CanMove(end,.04f,false)){Destroy(gameObject);return;}transform.position=end;age+=Time.deltaTime;if(age>2.2f)Destroy(gameObject);}
}
}
