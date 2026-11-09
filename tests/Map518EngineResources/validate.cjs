// Use official Khronos gltf-validator. Set NODE_PATH to its isolated installation.
const fs=require('node:fs');const path=require('node:path');const validator=require('gltf-validator');
const root=path.resolve(__dirname,'resources');
(async()=>{
 const report=await validator.validateString(fs.readFileSync(path.join(root,'tianlao518.gltf'),'utf8'),{
  uri:'tianlao518.gltf',maxIssues:200,
  externalResourceFunction:async uri=>{
   if(!/^textures\/[a-f0-9]{64}\.png$/.test(uri))throw new Error('unexpected external URI');
   return new Uint8Array(fs.readFileSync(path.join(root,uri)));
  }
 });
 const output=process.argv[2];if(output)fs.writeFileSync(output,JSON.stringify(report,null,2)+'\n');
 console.log(JSON.stringify({validatorVersion:report.validatorVersion,issues:report.issues}));
 if(report.issues.numErrors>0)process.exitCode=1;
})();
