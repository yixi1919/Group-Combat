// Diagnostic layouts only. Generated asset PNGs remain byte-for-byte unchanged.
const fs = require('fs');
const path = require('path');
const {createRequire} = require('module');
const runtimeRequire = createRequire('C:/Users/yixi/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/package.json');
const sharp = runtimeRequire('sharp');
const root = path.resolve(__dirname,'../..');
const art = path.join(root,'Assets/Resources/Art/FieldScifi02');
const roles = {
 U01:['盾卫','大方盾'],U02:['步枪手','短枪'],U03:['破甲手','长粗枪'],U04:['榴弹机兵','圆机体＋粗炮'],U05:['医疗兵','白帽＋药包'],U06:['工程兵','方头＋扳手'],
 E01:['爬行虫','锈褐扁圆'],E02:['铁壳兵','灰色六角'],E03:['针刺虫','灰紫长针'],E04:['毒爆虫','橄榄大圆'],E05:['护盾蜂','暗锈V形翼'],B01:['腐蚀母巢','灰紫身＋双毒囊'],B02:['钢铁督军','方体＋粗炮']
};
function label(text,width=240,height=32,size=15,color='#f0f4f5') {
 return Buffer.from(`<svg width="${width}" height="${height}"><text x="12" y="22" font-family="Microsoft YaHei, sans-serif" font-size="${size}" fill="${color}">${text}</text></svg>`);
}
(async()=>{
 const files=fs.readdirSync(art).filter(f=>f.endsWith('.png')).sort();
 const entries=[], assets=[], thumbs={};
 const sheet=[]; const cols=5, cw=240,ch=232;
 for(let i=0;i<files.length;i++){
  const name=path.basename(files[i],'.png'),id=name.split('_')[0],file=path.join(art,files[i]);
  const {data,info}=await sharp(file).ensureAlpha().raw().toBuffer({resolveWithObject:true});
  let minX=info.width,minY=info.height,maxX=-1,maxY=-1,transparent=0,edge=0;
  for(let y=0;y<info.height;y++)for(let x=0;x<info.width;x++){
   const a=data[(y*info.width+x)*4+3]; if(a===0)transparent++;
   if(a>16){minX=Math.min(minX,x);maxX=Math.max(maxX,x);minY=Math.min(minY,y);maxY=Math.max(maxY,y);if(x===0||y===0||x===info.width-1||y===info.height-1)edge++;}
  }
  if(transparent===0||maxX<0)throw Error('Invalid alpha: '+name);
  const box={left:minX,top:minY,width:maxX-minX+1,height:maxY-minY+1};
  const isBoss=id.startsWith('B');
  entries.push({name,pixelsPerUnit:box.height/(isBoss?2.2:1),pivotX:(minX+(box.width/2))/info.width,pivotY:1-(maxY+1)/info.height});
  assets.push({id,name:roles[id][0],recognitionCue:roles[id][1],file:'Assets/Resources/Art/FieldScifi02/'+files[i],prefabKey:'Art/FieldScifi02/Prefabs/'+name,sourceWidth:info.width,sourceHeight:info.height,visibleBounds:box,transparentFraction:Number((transparent/(info.width*info.height)).toFixed(4)),edgeOpaquePixels:edge,visibleWorldHeight:isBoss?2.2:1,maxImportSize:isBoss?256:128,frames:1});
  const left=(i%cols)*cw,top=Math.floor(i/cols)*ch;
  sheet.push({input:label(id+' '+roles[id][0]),left,top});
  const large=await sharp(file).extract(box).resize(112,112,{fit:'inside'}).png().toBuffer({resolveWithObject:true});
  sheet.push({input:large.data,left:left+Math.round((cw-large.info.width)/2),top:top+36});
  for(const [j,size] of [32,48,64].entries()){
   const thumb=await sharp(file).extract(box).resize(size,size,{fit:'inside'}).png().toBuffer({resolveWithObject:true});
   sheet.push({input:thumb.data,left:left+18+j*72+Math.round((64-thumb.info.width)/2),top:top+154+64-thumb.info.height});
  }
  sheet.push({input:label('32 px         48 px         64 px',240,24,12,'#a5b6bf'),left,top:top+209});
  thumbs[name]={file,box};
 }
 fs.writeFileSync(path.join(__dirname,'import-geometry.json'),JSON.stringify({entries},null,2));
 fs.writeFileSync(path.join(__dirname,'manifest.json'),JSON.stringify({schemaVersion:1,purpose:'in-world small crowd sprites',generator:'built-in image_gen',reference:'https://juicybeast.itch.io/right-click-to-necromance',targetNormalVisiblePixels:[32,48],assets},null,2));
 await sharp({create:{width:cols*cw,height:Math.ceil(files.length/cols)*ch,channels:4,background:'#27373e'}}).composite(sheet).png().toFile(path.join(__dirname,'contact-sheet.png'));
 const allies=Object.keys(thumbs).filter(n=>n.startsWith('U')).sort(),enemies=Object.keys(thumbs).filter(n=>n.startsWith('E')).sort(),bosses=Object.keys(thumbs).filter(n=>n.startsWith('B')).sort();
 if(allies.length===6&&enemies.length===5&&bosses.length===2){
  const crowd=[{input:label('120 小单位 + 2 Boss · 32 px',390,40,17,'#172b2b'),left:0,top:10}];
  for(let i=0;i<2;i++){
   const t=thumbs[bosses[i]],im=await sharp(t.file).extract(t.box).resize(72,72,{fit:'inside'}).png().toBuffer({resolveWithObject:true});
   crowd.push({input:im.data,left:95+i*135-Math.floor(im.info.width/2),top:58});
  }
  for(let row=0;row<12;row++)for(let col=0;col<10;col++){
   const list=row<6?allies:enemies,t=thumbs[list[(row*3+col)%list.length]];
   const im=await sharp(t.file).extract(t.box).resize(32,32,{fit:'inside'}).png().toBuffer({resolveWithObject:true});
   crowd.push({input:im.data,left:7+col*38+Math.floor((32-im.info.width)/2)+(row%2)*2,top:173+row*47+(32-im.info.height)});
  }
  crowd.push({input:label('静态尺寸预览 · 非真机性能测试',390,36,14,'#172b2b'),left:0,top:798});
  await sharp({create:{width:390,height:844,channels:4,background:'#697780'}}).composite(crowd).png().toFile(path.join(__dirname,'crowd-390x844.png'));
 }
 const cards=assets.map(a=>`<article><h3>${a.id} ${a.name}</h3><img src="../../${a.file}" style="width:160px;height:160px;object-fit:contain"><p>${a.recognitionCue}</p></article>`).join('');
 fs.writeFileSync(path.join(__dirname,'preview.html'),`<!doctype html><meta charset="utf-8"><title>军团幸存者 低饱和科幻场景单位</title><style>body{background:#17282d;color:#edf5f4;font:16px 'Microsoft YaHei',sans-serif;margin:28px}main{display:flex;gap:16px;flex-wrap:wrap}article{background:#30444b;padding:16px;width:180px}h1{font-size:28px}p{color:#a9c2c4}section{display:flex;gap:28px;flex-wrap:wrap}.crowd{width:390px;height:844px}.sheet{max-width:100%;height:auto}</style><h1>低饱和科幻场景单位 · FieldScifi02</h1><p>低饱和涂装、简洁装甲切面、单一道具。普通单位 32–48 px。静态美术预览，不代表实机性能。</p><section><img class="crowd" src="crowd-390x844.png"><img class="sheet" src="contact-sheet.png"></section><main>${cards}</main>`);
 const result={count:assets.length,alphaPass:assets.every(a=>a.transparentFraction>0),edgeWarnings:assets.filter(a=>a.edgeOpaquePixels>0).map(a=>a.id),crowdPreview:assets.length===13};
 fs.writeFileSync(path.join(__dirname,'image-validation.json'),JSON.stringify(result,null,2));
 console.log(JSON.stringify(result));
})();

