import fs from 'node:fs/promises';
import {createRequire} from 'node:module';
import {fileURLToPath} from 'node:url';
const require=createRequire(import.meta.url),sharp=require(process.argv[2]||'sharp');
const output=new URL('../../Assets/Resources/Art/EnemyMelee80/',import.meta.url);
await fs.mkdir(output,{recursive:true});
const angles=[120,90,60,30,0],frames=[];
const jaw='M0 0 C24 -34 88 -34 120 0 C80 -16 34 -16 0 0 Z';
for(let i=0;i<angles.length;i++){
 const half=angles[i]/2;
 const svg=`<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="0 0 256 256"><g fill="#df0000" transform="translate(44 128)"><path d="${jaw}" transform="rotate(${-half})"/><path d="${jaw}" transform="rotate(${half}) scale(1 -1)"/></g></svg>`;
 await fs.writeFile(new URL(`frame-${i}.svg`,import.meta.url),svg);
 frames.push(await sharp(Buffer.from(svg)).png().toBuffer());
}
await sharp({create:{width:1280,height:256,channels:4,background:{r:0,g:0,b:0,alpha:0}}}).composite(frames.map((input,i)=>({input,left:i*256,top:0}))).png().toFile(fileURLToPath(new URL('Clamp.png',output)));
await fs.writeFile(new URL('manifest.json',import.meta.url),JSON.stringify({frames:5,angles,cell:256,hinge:[44,128],spriteRect:[20,16,160,224],forwardLength:120,style:'flat solid red, no texture or highlights'},null,2));
console.log('Generated five flat-red vector frames: '+angles.join(', ')+' degrees.');
