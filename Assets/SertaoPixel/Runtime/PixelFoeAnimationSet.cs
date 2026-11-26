using UnityEngine;
namespace Angico.PixelWorld {
public sealed class PixelFoeAnimationSet:ScriptableObject {
 public Sprite[] humans,fauna;
 readonly System.Collections.Generic.Dictionary<Sprite,Sprite> runtime=new System.Collections.Generic.Dictionary<Sprite,Sprite>();
 Sprite Runtime(Sprite source){if(!source)return null;if(runtime.TryGetValue(source,out var sprite))return sprite;var rect=source.rect;sprite=Sprite.Create(source.texture,rect,new Vector2(source.pivot.x/rect.width,source.pivot.y/rect.height),source.pixelsPerUnit,0,SpriteMeshType.FullRect);sprite.name=source.name;runtime.Add(source,sprite);return sprite;}

 public Sprite Frame(int art,int direction,int frame,bool shooting){frame=Mathf.Clamp(frame,0,7);if(art>=16&&art<=18){int row=(art-16)*4+(shooting&&direction==2?3:direction==2?0:direction==0?1:2);int index=row*8+frame;return humans!=null&&index<humans.Length?Runtime(humans[index]):null;}int animal=art==8?0:art==9?1:art==11?2:art==12?3:art==13?4:art==14?5:art==15?6:art==19?7:-1;return animal>=0&&fauna!=null&&animal*8+frame<fauna.Length?Runtime(fauna[animal*8+frame]):null;}
}
public sealed class PixelAmbientAnimation:MonoBehaviour {
 public SertaoPixelWorld world;public SpriteRenderer visual;public int art=19;
 Vector3 restScale;
 void Start(){restScale=visual.transform.localScale;}
 void Update(){if(!world||!visual||!world.Playing||world.IsPaused||JourneyInterface.Blocked||JourneyMetamorphosis.Active)return;
  // The village elder keeps his own sprite, never a frame from the fauna atlas.
  visual.sprite=world.props[art];
  float breath=Mathf.Sin(Time.time*2.4f)*.009f;
  visual.transform.localScale=Vector3.Scale(restScale,new Vector3(1-breath*.3f,1+breath,1));
 }
}public sealed class PixelEnemyBolt:MonoBehaviour {
 public SertaoPixelWorld world;public Vector2 direction;public float speed=6.5f;public int damage=1;float age;
 void Update(){if(!world||!world.Playing||world.IsPaused||JourneyInterface.Blocked||JourneyMetamorphosis.Active)return;float step=speed*Time.deltaTime;var from=(Vector2)transform.position;var target=(Vector2)world.Player.position+Vector2.up*.35f;var end=from+direction*step;float along=Mathf.Clamp(Vector2.Dot(target-from,direction),0,step);if(Vector2.Distance(target,from+direction*along)<.32f){world.Damage(damage);Destroy(gameObject);return;}if(!world.CanMove(end,.04f,false)){Destroy(gameObject);return;}transform.position=end;age+=Time.deltaTime;if(age>2.2f)Destroy(gameObject);}
}
}


