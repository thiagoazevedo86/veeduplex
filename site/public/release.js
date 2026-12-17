'use strict'
const publicPreview = true
const releaseFiles = [
 ['VeeDuplex-Setup.exe',329216,'9d18badd6667c71cd3d5218096c6a8e511b7e8c05c3210bfd5bc597e135d470b'],
 ['VeeDuplex-Portable.zip',373632,'b1a88e8593b08d310b6d1234c81a38435b8fe8c7f890b56a013724d1622540c2']
]
const releaseLabels = [
 ['Baixar para Windows','Beta 0.2.5 sem assinatura digital','Baixar o VeeDuplex','A Microsoft está verificando o cadastro da Veelix como desenvolvedora. O VeeDuplex ainda não está na Microsoft Store. A solicitação de assinatura à SignPath Foundation está em análise.',
 'O Windows pode mostrar “Editor desconhecido” ou bloquear a execução. Se aparecer um alerta, pare e mantenha as proteções ativas.',
 'Baixar instalador','Versão portátil','Privacidade','Verificar o arquivo','Selecione o EXE ou ZIP que você baixou do GitHub. O navegador calcula o SHA-256 aqui mesmo, sem enviar o arquivo.',
 'Escolher arquivo','O arquivo corresponde à versão beta 0.2.5.','O arquivo não corresponde a esta versão. Não o execute.','Não foi possível verificar. Consulte o manifesto SHA-256 no GitHub.',
 'A comparação confirma que os arquivos são idênticos. Ela não identifica o editor nem garante que o programa seja seguro.','Ver testes no GitHub','Comparando…'],
 ['Download for Windows','Unsigned Beta 0.2.5','Download VeeDuplex','Microsoft is verifying the Veelix developer account. VeeDuplex is not yet on the Microsoft Store. Our application for code signing with the SignPath Foundation is under review.',
 'Windows may display “Unknown publisher” or block the app. If a warning appears, stop and keep your protections enabled.',
 'Download installer','Portable ZIP','Privacy','Verify your download','Choose the EXE or ZIP you downloaded from GitHub. Your browser calculates its SHA-256 locally. The file stays on your device.',
 'Choose file','File matches beta 0.2.5.','This file does not match this release. Do not run it.','Verification unavailable. Check the SHA-256 manifest on GitHub.',
 'A match confirms identical file contents. It does not identify the publisher or guarantee safety.','View tests on GitHub','Checking…'],
 ['Descargar para Windows','Beta 0.2.5 sin firma digital','Descargar VeeDuplex','Microsoft está verificando la cuenta de desarrollador de Veelix. VeeDuplex aún no está en Microsoft Store. La solicitud de firma a SignPath Foundation está en revisión.',
 'Windows puede mostrar “Editor desconocido” o bloquear la ejecución. Si aparece una alerta, detente y mantén activas las protecciones.',
 'Descargar instalador','ZIP portátil','Privacidad','Verificar la descarga','Elige el EXE o ZIP descargado de GitHub. El navegador calcula su SHA-256 en tu dispositivo sin enviar el archivo.',
 'Elegir archivo','El archivo coincide con la versión beta 0.2.5.','El archivo no coincide con esta versión. No lo ejecutes.','No se pudo verificar. Consulta el manifiesto SHA-256 en GitHub.',
 'La comparación confirma que los archivos son idénticos. No identifica al editor ni garantiza la seguridad.','Ver pruebas en GitHub','Verificando…']
]
function presentRelease(id) {
 if (!publicPreview) return
 const repo='https://github.com/thiagoazevedo86/veeduplex/'
 const base=repo+'releases/download/v0.2.5-preview/'
 const [cta,status,title,review,warning,setup,zip,policy,verify,description,choose,ok,bad,fail,limit,tests,busy]=releaseLabels[id]
 const audit=[
 'Auditoria em andamento. O Defender sinalizou o instalador 0.2.4. A versão 0.2.5 compartilha parte desse código. Se houver um alerta, pare. Não permita a ameaça nem crie exclusões.',
 'Security review in progress. Defender flagged the 0.2.4 installer. Version 0.2.5 shares some of that code. Stop if alerted. Do not allow the threat or add exclusions.',
 'Auditoría en curso. Defender detectó el instalador 0.2.4. La versión 0.2.5 comparte parte del código. Si aparece una alerta, detente. No permitas la amenaza ni agregues exclusiones.'
 ][id]
 const action=document.querySelector('.actions a')
 action.href='#download'
 action.querySelector('span').textContent=cta
 action.className='primary'
 document.querySelector('#start').className='more'
 const note=document.querySelector('#preview-status')
 note.textContent=status+' · '+audit
 note.hidden=false
 const faq=document.querySelector('#questions details')
 faq.querySelector('p').textContent=review+' '+warning
 const box=document.querySelector('#download')
 box.hidden=false
 box.replaceChildren()
 function add(parent,tag,text,cls=''){
   const el=document.createElement(tag)
   el.className=cls
   el.textContent=text
   parent.append(el)
   return el
 }
 function link(parent,label,url,cls){
   const el=add(parent,'a',label,cls)
   el.href=url
   return el
 }
 link(faq,cta,'#download')
 const left=add(box,'div','','release-info')
 add(left,'small','Windows 11 x64 · MIT')
 add(left,'h2',title)
 add(left,'strong',status,'unsigned')
 add(left,'p',review)
 add(left,'p',audit,'caution')
 const buttons=add(left,'div','','packages')
 link(buttons,setup,base+releaseFiles[0][0],'primary')
 link(buttons,zip,base+releaseFiles[1][0],'portable')
 const links=add(left,'div','','proof')
 for(const [text,url] of [['GitHub',repo+'releases/tag/v0.2.5-preview'],[tests,repo+'actions/runs/50060542272'],[policy,repo+'blob/main/PRIVACY.md'],['Code signing policy',repo+'blob/main/SECURITY.md']]) link(links,text,url)

 const panel=add(box,'div','','verify-panel')
 add(panel,'small','VeeDuplex  /  SHA-256')
 add(panel,'h3',verify)
 add(panel,'p',description)
 const input=add(panel,'input','')
 input.type='file'
 input.accept='.exe,.zip'
 input.hidden=true
 const picker=add(panel,'button',choose,'portable')
 picker.onclick=()=>input.click()
 const result=add(panel,'output','')
 result.setAttribute('aria-live','polite')
 input.onchange=async()=>{
   const file=input.files[0]
   if(!file)return
   input.value=''
   picker.disabled=true
   result.className=''
   result.textContent=busy
   try{
     const candidate=releaseFiles.find(([,size])=>size===file.size)
     if(!candidate){result.className='different';result.textContent=bad;return}
     const bytes=await crypto.subtle.digest('SHA-256',await file.arrayBuffer())
     const digest=Array.from(new Uint8Array(bytes),b=>b.toString(16).padStart(2,'0')).join('')
     const match=digest===candidate[2]
     result.className=match?'equal':'different'
     result.textContent=match?ok:bad
     if(match)add(result,'span',candidate[0])
     add(result,'code',digest)
   }catch{result.textContent=fail}
   finally{picker.disabled=false}
 }
 add(panel,'p',limit,'limit')
 link(panel,'SHA256SUMS.txt',base+'SHA256SUMS.txt')
}