using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Shop10WorldPreview
{
    public static void AddEnvironment(Scene scene)
    {
        for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++)Sprite(scene,"Ground",new Vector2(x*12,y*12),new Vector2(12,12),-1000);
        Sprite(scene,"Barricade",new Vector2(-2,-2.5f),new Vector2(2.8f,1.2f),10250);
        Sprite(scene,"Rubble",new Vector2(2,-1.8f),new Vector2(2.2f,1.4f),10180);
    }
    private static void Sprite(Scene scene,string name,Vector2 position,Vector2 size,int order)
    {
        var go=new GameObject(name);SceneManager.MoveGameObjectToScene(go,scene);go.layer=31;go.transform.position=position;
        var r=go.AddComponent<SpriteRenderer>();r.sprite=Resources.Load<Sprite>("Art/Shop10/"+name);r.sortingOrder=order;
        go.transform.localScale=new Vector3(size.x/r.sprite.bounds.size.x,size.y/r.sprite.bounds.size.y,1);
    }
}
