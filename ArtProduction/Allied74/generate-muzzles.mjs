import fs from 'node:fs/promises';
import {createRequire} from 'node:module';
import {fileURLToPath} from 'node:url';
const require=createRequire(import.meta.url);
const sharp=require(process.argv[2]||'sharp');
const root=new URL('../../',import.meta.url);
const out=new URL('Assets/Resources/Art/Allied73/',root);
const sources=new URL('./sources/',import.meta.url);
await fs.mkdir(sources,{recursive:true});
// Three native SVG frames per role: ignition, full flash, fading spark.
const colors=[['#ff594b','#691b23'],['#4cbdff','#124675'],['#bf7aff','#4c246c'],['#ffb445','#754014'],['#59ed91','#155333'],['#ffe45b','#67500a'],['#66efff','#165267']];
const previews=[];
for(let i=0;i<7;i++){
 const frames=[]; const name=`U0${i+1}_Muzzle`;
 for(let n=0;n<3;n++){
  const [color,edge]=colors[i], scale=[.58,1,.34][n];
  const svg=`<svg xmlns="http://www.w3.org/2000/svg" width="256" height="256" viewBox="-128 -128 256 256"><g transform="scale(${scale})" opacity="${n===2?.65:1}"><path d="M-84 0L-32 -16L-37 -47L-5 -28L35 -70L30 -23L100 0L30 23L35 70L-5 28L-37 47L-32 16Z" fill="${color}" stroke="${edge}" stroke-width="9" stroke-linejoin="round"/><path d="M-55 0L-14 -10L-12 -29L5 -13L51 0L5 13L-12 29L-14 10Z" fill="#fffce9"/><ellipse cx="-36" cy="0" rx="18" ry="9" fill="#ffffff"/></g></svg>`;
  await fs.writeFile(new URL(`${name}_${n}.svg`,sources),svg);
  frames.push(await sharp(Buffer.from(svg)).png().toBuffer());
 }
 await sharp({create:{width:768,height:256,channels:4,background:{r:0,g:0,b:0,alpha:0}}}).composite(frames.map((input,j)=>({input,left:j*256,top:0}))).png().toFile(fileURLToPath(new URL(name+'.png',out)));
 frames.forEach((input,j)=>previews.push({input,left:j*256,top:i*256}));
}
await sharp({create:{width:768,height:1792,channels:4,background:'#324052'}}).composite(previews).png().toFile(fileURLToPath(new URL('muzzle-contact-sheet.png',import.meta.url)));
console.log('Generated 7 role-colored muzzle sheets, 3 frames each.');
