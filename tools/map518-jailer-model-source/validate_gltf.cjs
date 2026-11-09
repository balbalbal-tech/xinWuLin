const fs=require('fs'),path=require('path');
const validator=require(process.argv[2]);const dir=path.resolve(process.argv[3]);
(async()=>{const reports=[];for(const name of ['npc_10092','wea_npc_10081_stick']){
 const result=await validator.validateBytes(new Uint8Array(fs.readFileSync(path.join(dir,name+'.gltf'))),{uri:name+'.gltf',externalResourceFunction:async uri=>{const target=path.resolve(dir,decodeURIComponent(uri));if(!target.startsWith(dir+path.sep))throw Error('resource path');return new Uint8Array(fs.readFileSync(target));}});
 reports.push({name,validatorVersion:validator.version(),issues:result.issues});if(result.issues.numErrors||result.issues.numWarnings)process.exitCode=1;
}fs.writeFileSync(path.join(dir,'khronos-validation.json'),JSON.stringify(reports,null,2)+'\n');console.log(JSON.stringify(reports));})().catch(e=>{console.error(e);process.exitCode=1;});
