// Read-only color measurements and QA layout; source artwork is never modified.
const fs=require('fs'),path=require('path');
const {createRequire}=require('module');
const sharp=createRequire('C:/Users/yixi/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/package.json')('sharp');
const root=path.resolve(__dirname,'../..');
const oldRoot=path.join(root,'Assets/Resources/Art/FieldChibi01');
const newRoot=path.join(root,'Assets/Resources/Art/FieldScifi02');
async function inspect(file){
 const {data,info}=await sharp(file).ensureAlpha().raw().toBuffer({resolveWithObject:true});
 let total=0,count=0,minX=info.width,minY=info.height,maxX=-1,maxY=-1;
 for(let y=0;y<info.height;y++)for(let x=0;x<info.width;x++){
  const i=(y*info.width+x)*4;if(data[i+3]<=128)continue;
  minX=Math.min(minX,x);minY=Math.min(minY,y);maxX=Math.max(maxX,x);maxY=Math.max(maxY,y);
  const max=Math.max(data[i],data[i+1],data[i+2]),min=Math.min(data[i],data[i+1],data[i+2]);
  if(max>64){total+=(max-min)/max;count++;}
 }
 return {saturation:total/Math.max(1,count),box:{left:minX,top:minY,width:maxX-minX+1,height:maxY-minY+1}};
}
function text(s,w=500,h=32){return Buffer.from(`<svg width="${w}" height="${h}"><text x="16" y="23" fill="#dce6ec" font-size="16" font-family="Microsoft YaHei, sans-serif">${s}</text></svg>`);}
(async()=>{
 const files=fs.readdirSync(newRoot).filter(f=>f.endsWith('.png')).sort(),rows=[],layers=[];
 layers.push({input:text('单位           原 Q 版          低饱和科幻版'),left:0,top:8});
 for(let j=0;j<files.length;j++){
  const file=files[j],a=await inspect(path.join(oldRoot,file)),b=await inspect(path.join(newRoot,file));
  rows.push({unit:file.slice(0,-4),oldMeanSaturation:Number(a.saturation.toFixed(4)),newMeanSaturation:Number(b.saturation.toFixed(4))});
  const top=48+j*80;
  layers.push({input:text(file.split('_')[0],100,32),left:0,top:top+17});
  for(const [i,item] of [{file:path.join(oldRoot,file),box:a.box},{file:path.join(newRoot,file),box:b.box}].entries()){
   const img=await sharp(item.file).extract(item.box).resize(56,56,{fit:'inside'}).png().toBuffer({resolveWithObject:true});
   layers.push({input:img.data,left:145+i*180+Math.floor((56-img.info.width)/2),top:top+Math.floor((56-img.info.height)/2)});
  }
 }
 const meanOld=rows.reduce((a,r)=>a+r.oldMeanSaturation,0)/rows.length,meanNew=rows.reduce((a,r)=>a+r.newMeanSaturation,0)/rows.length;
 const result={method:'Mean HSV saturation of source pixels with alpha > 128 and value > 64/255; each unit has equal weight. This measures color, not recognizability.',units:rows,meanOld:Number(meanOld.toFixed(4)),meanNew:Number(meanNew.toFixed(4)),relativeReduction:Number((1-meanNew/meanOld).toFixed(4))};
 fs.writeFileSync(path.join(__dirname,'palette-validation.json'),JSON.stringify(result,null,2));
 await sharp({create:{width:500,height:48+files.length*80,channels:4,background:'#27373e'}}).composite(layers).png().toFile(path.join(__dirname,'before-after.png'));
 console.log(JSON.stringify({units:rows.length,meanOld:result.meanOld,meanNew:result.meanNew,relativeReduction:result.relativeReduction}));
})();
