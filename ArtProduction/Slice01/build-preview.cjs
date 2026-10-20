// QA layout only: source PNGs are never modified.
const fs = require('fs');
const path = require('path');
const { createRequire } = require('module');
const runtimeRequire = createRequire('C:/Users/yixi/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/package.json');
const sharp = runtimeRequire('sharp');
const root = path.resolve(__dirname, '../..');
const art = path.join(root, 'Assets/Resources/Art/Slice01');
const names = {U01:'盾卫',U02:'步枪手',U03:'破甲手',U04:'榴弹机兵',U05:'医疗兵',U06:'工程兵',E01:'爬行虫',E02:'铁壳兵',E03:'针刺虫',E04:'毒爆虫',E05:'护盾蜂',B01:'腐蚀母巢',B02:'钢铁督军',ENV:'荒原地面'};
(async () => {
 const files = fs.readdirSync(art).filter(f=>f.endsWith('.png')).sort();
 const manifest = {schemaVersion:1,balanceVersion:'0.1',generator:'built-in image_gen',sourceDocuments:['../军团幸存者_详细游戏策划案.docx','../军团幸存者_数值平衡与配置表.xlsx'],assets:[]};
 const composite=[]; const cols=5, cellW=260, cellH=280;
 for(let i=0;i<files.length;i++) {
  const file=files[i], id=file.split('_')[0], full=path.join(art,file);
  const {data,info}=await sharp(full).ensureAlpha().raw().toBuffer({resolveWithObject:true});
  let clear=0, minX=info.width,minY=info.height,maxX=-1,maxY=-1, edge=0;
  for(let y=0;y<info.height;y++)for(let x=0;x<info.width;x++) {
   const a=data[(y*info.width+x)*4+3];
   if(a===0)clear++;
   if(a>16){minX=Math.min(minX,x);minY=Math.min(minY,y);maxX=Math.max(maxX,x);maxY=Math.max(maxY,y);if(x===0||y===0||x===info.width-1||y===info.height-1)edge++;}
  }
  const entity=id!=='ENV';
  if(entity && clear===0) throw Error('Missing transparency: '+file);
  const item={id,name:names[id],file:'Assets/Resources/Art/Slice01/'+file,key:'Art/Slice01/'+file.slice(0,-4),prefabKey:'Art/Slice01/Prefabs/'+file.slice(0,-4),width:info.width,height:info.height,transparentFraction:Number((clear/(info.width*info.height)).toFixed(4)),visibleBounds:[minX,minY,maxX,maxY],edgeOpaquePixels:edge,animation:'single static frame'};
  manifest.assets.push(item);
  const left=(i%cols)*cellW,top=Math.floor(i/cols)*cellH;
  const image=await sharp(full).resize(220,210,{fit:'contain',background:'#283640'}).png().toBuffer();
  composite.push({input:image,left:left+20,top:top+42});
  if(entity)composite.push({input:await sharp(full).resize(64,64,{fit:'contain',background:'#66747b'}).png().toBuffer(),left:left+184,top:top+198});
  const label=Buffer.from(`<svg width="260" height="40"><text x="16" y="24" font-family="Microsoft YaHei, sans-serif" font-size="17" fill="#edf4f8">${id} ${names[id]}</text></svg>`);
  composite.push({input:label,left,top});
 }
 fs.writeFileSync(path.join(__dirname,'manifest.json'),JSON.stringify(manifest,null,2));
 await sharp({create:{width:cols*cellW,height:Math.ceil(files.length/cols)*cellH,channels:4,background:'#17242c'}}).composite(composite).png().toFile(path.join(__dirname,'contact-sheet.png'));
 const cards=manifest.assets.map(a=>`<article><h2>${a.id} ${a.name}</h2><img src="../../${a.file}"><footer>${a.width}×${a.height} · 透明 ${Math.round(a.transparentFraction*100)}%</footer></article>`).join('');
 fs.writeFileSync(path.join(__dirname,'preview.html'),`<!doctype html><meta charset="utf-8"><title>军团幸存者 首批素材</title><style>body{background:#101b24;color:#e5eef5;font:16px 'Microsoft YaHei',sans-serif;margin:36px}h1{font-size:30px}p{color:#aabecb}main{display:grid;grid-template-columns:repeat(auto-fit,minmax(220px,1fr));gap:16px}article{background:#283640;border:1px solid #405461;padding:16px}h2{font-size:18px}img{height:210px;width:100%;object-fit:contain}footer{color:#aabecb;font-size:13px}</style><h1>军团幸存者 · 第一批切片素材</h1><p>6 兵种 / 5 敌人 / 2 Boss / 1 地面 · 静态精灵 · v0.1</p><p>这是美术资源对照，不是可玩 Demo。接入说明见 README.md。</p><main>${cards}</main>`);
 console.log(JSON.stringify({count:files.length,alphaPass:manifest.assets.filter(a=>a.id!=='ENV').every(a=>a.transparentFraction>0),edgeWarnings:manifest.assets.filter(a=>a.id!=='ENV'&&a.edgeOpaquePixels>0).map(a=>a.id)},null,2));
})();
