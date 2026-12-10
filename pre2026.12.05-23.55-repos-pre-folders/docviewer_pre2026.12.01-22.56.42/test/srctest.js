const fs=require('fs');
const els={};
function el(id){return els[id]||(els[id]={id,innerHTML:'',value:'',textContent:'',disabled:false,addEventListener(){},click(){}});}
global.document={getElementById:el}; global.window={addEventListener(){},scrollTo(){}};
const ORIGIN='http://127.0.0.1:'+process.argv[2]+'/docviewer/';
global.location={hash:'',search:process.argv[3]||''};
const rf=global.fetch; global.fetch=(u,o)=>rf(new URL(u,ORIGIN).href,o);
let src=fs.readFileSync(process.argv[4]||__dirname+'/../viewer.js','utf8');
src+='\nglobalThis.__t={parseSrc,parseListing,get docs(){return docs}};';
(0,eval)(src);
const t=globalThis.__t; let fails=0;
function ck(n,c){console.log(c?'PASS':'FAIL',n); if(!c)fails++;}
ck('src plain',JSON.stringify(t.parseSrc('?src=docs'))==='{"ok":true,"url":"docs/"}');
ck('src space',t.parseSrc('?src=..%2Fbot%20docs').url==='../bot%20docs/');
ck('src plus',t.parseSrc('?a=1&src=bot+docs/').url==='bot%20docs/');
for(const bad of ['?src=http://evil.test/x','?src=//evil.test/x','?src=javascript:alert(1)','?src=C:%5Cx','?src=a%5Cb','?src=%E0%A4%A','?src=','?src=%20'])
  ck('reject '+bad,t.parseSrc(bad).ok===false);
ck('no src',t.parseSrc('?x=1').why==='none');
const L=t.parseListing('<a href="../">..</a><a href="?C=N">n</a><a href=".super/">.super/</a><a href="sub%20dir/">s</a><a href="a%20b.md">a b.md</a><a href="/abs">x</a><a href="http://x/y.md">x</a><a href="p&amp;q.md">p</a>');
ck('listing',JSON.stringify(L)===JSON.stringify([{name:'.super',dir:true},{name:'sub dir',dir:true},{name:'a b.md',dir:false},{name:'p&q.md',dir:false}]));
setTimeout(()=>{
  if(process.argv[3]){
    const d=t.docs.map(x=>x.path); console.log(d);
    ck('docs found', process.argv[5]? d.length==+process.argv[5] : true);
    ck('readme open', /Readme/.test(els.page.innerHTML) && /hello/.test(els.page.innerHTML));
    ck('index built', /2026.01.01-01.01|plan/.test(els.side.innerHTML));
    console.log(els.count.textContent);
  }
  console.log(fails?'FAILS '+fails:'ALL PASS'); process.exit(fails?1:0);
},1500);
