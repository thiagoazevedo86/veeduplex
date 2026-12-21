'use strict'
const releaseVersion = '0.2.7'
const publicPreview = true
const releaseFiles = [
 ['VeeDuplex-Setup.exe',356864,'ff1a4861d4c799e9f33dc514df53926d71b9718399864383bc87117fda9913ab'],
 ['VeeDuplex-Portable.zip',383388,'0b0378f3dd8b550cc13f30a321421e83fe0b95712149e39dc7afb9cfcb144889']
]
const releaseLabels = [
 ['Baixar para Windows','Beta '+releaseVersion+' sem assinatura digital','Baixar o VeeDuplex','A Microsoft está verificando o cadastro da Veelix como desenvolvedora. O VeeDuplex ainda não está na Microsoft Store. A solicitação de assinatura à SignPath Foundation está em análise.',
 'O Windows pode mostrar “Editor desconhecido” ou bloquear a execução. Se aparecer um alerta, pare e mantenha as proteções ativas.',
 'Baixar instalador','Versão portátil','Privacidade','Verificar o arquivo','Selecione o EXE ou ZIP que você baixou do GitHub. O navegador calcula o SHA-256 aqui mesmo, sem enviar o arquivo.',
 'Escolher arquivo','O arquivo corresponde à versão beta '+releaseVersion+'.','O arquivo não corresponde a esta versão. Não o execute.','Não foi possível verificar. Consulte o manifesto SHA-256 no GitHub.',
 'A comparação confirma que os arquivos são idênticos. Ela não identifica o editor nem garante que o programa seja seguro.','Ver testes no GitHub','Comparando…'],
 ['Download for Windows','Unsigned Beta '+releaseVersion,'Download VeeDuplex','Microsoft is verifying the Veelix developer account. VeeDuplex is not yet on the Microsoft Store. Our application for code signing with the SignPath Foundation is under review.',
 'Windows may display “Unknown publisher” or block the app. If a warning appears, stop and keep your protections enabled.',
 'Download installer','Portable ZIP','Privacy','Verify your download','Choose the EXE or ZIP you downloaded from GitHub. Your browser calculates its SHA-256 locally. The file stays on your device.',
 'Choose file','File matches beta '+releaseVersion+'.','This file does not match this release. Do not run it.','Verification unavailable. Check the SHA-256 manifest on GitHub.',
 'A match confirms identical file contents. It does not identify the publisher or guarantee safety.','View tests on GitHub','Checking…'],
 ['Descargar para Windows','Beta '+releaseVersion+' sin firma digital','Descargar VeeDuplex','Microsoft está verificando la cuenta de desarrollador de Veelix. VeeDuplex aún no está en Microsoft Store. La solicitud de firma a SignPath Foundation está en revisión.',
 'Windows puede mostrar “Editor desconocido” o bloquear la ejecución. Si aparece una alerta, detente y mantén activas las protecciones.',
 'Descargar instalador','ZIP portátil','Privacidad','Verificar la descarga','Elige el EXE o ZIP descargado de GitHub. El navegador calcula su SHA-256 en tu dispositivo sin enviar el archivo.',
 'Elegir archivo','El archivo coincide con la versión beta '+releaseVersion+'.','El archivo no coincide con esta versión. No lo ejecutes.','No se pudo verificar. Consulta el manifiesto SHA-256 en GitHub.',
 'La comparación confirma que los archivos son idénticos. No identifica al editor ni garantiza la seguridad.','Ver pruebas en GitHub','Verificando…']
]
function presentRelease(id) {
 if (!publicPreview) return
 const repo='https://github.com/thiagoazevedo86/veeduplex/'
 const base=repo+'releases/download/v'+releaseVersion+'-preview/'
 const [cta,status,title,review,warning,setup,zip,policy,verify,description,choose,ok,bad,fail,limit,tests,busy]=releaseLabels[id]
 const action=document.querySelector('.actions a')
 action.href='#download'
 action.querySelector('span').textContent=cta
 action.className='primary'
 document.querySelector('#start').className='more'
 const note=document.querySelector('#preview-status')
 note.textContent=status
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
 const faqButton=link(faq,cta,'#download','primary faq-download')
 faqButton.insertAdjacentHTML('beforeend',icon('down'))
 const left=add(box,'div','','release-info')
 add(left,'small','Windows 11 x64 · MIT')
 add(left,'h2',title)
 add(left,'strong',status,'unsigned')
 add(left,'p',review)
 add(left,'p',warning,'caution')
 const buttons=add(left,'div','','packages')
 link(buttons,setup,base+releaseFiles[0][0],'primary')
 link(buttons,zip,base+releaseFiles[1][0],'portable')
 const links=add(left,'div','','proof')
 for(const [text,url] of [[['Projeto','Project','Proyecto'][id],repo],[['Versões','Releases','Versiones'][id],repo+'releases/tag/v'+releaseVersion+'-preview'],[tests,repo+'actions/runs/50687314722'],[policy,repo+'blob/main/PRIVACY.md'],[['Assinatura digital','Code signing policy','Firma digital'][id],repo+'blob/main/SECURITY.md']]) link(links,text,url)

 const [heading,first,second,advice]=[
   ['Por que o Windows mostra esse aviso?','O SmartScreen não reconheceu o aplicativo. “Mais informações” mostra os detalhes do arquivo.','“Fornecedor desconhecido” indica que o Windows não confirmou a identidade do editor. O instalador se chama VeeDuplex-Setup.exe.','Baixe apenas da página oficial do VeeDuplex no GitHub. Se tiver dúvidas, escolha “Não executar”. Mantenha as proteções do Windows ativas.'],
   ['Why does Windows show this warning?','SmartScreen did not recognize the app. “More info” shows file details. Screenshots are in Portuguese.','“Unknown publisher” means Windows could not verify the publisher. The installer is named VeeDuplex-Setup.exe.','Only download from the official VeeDuplex GitHub release page. If unsure, choose “Don’t run”. Keep Windows protections enabled.'],
   ['¿Por qué aparece este aviso de Windows?','SmartScreen no reconoció la aplicación. “Más información” muestra los detalles. Las capturas están en portugués.','“Editor desconocido” indica que Windows no pudo verificar la identidad del editor. El instalador se llama VeeDuplex-Setup.exe.','Descarga solo desde la página oficial de VeeDuplex en GitHub. Si tienes dudas, elige “No ejecutar”. Mantén activas las protecciones de Windows.']
 ][id]
 const [meaning,why,cost,optional,check,help]=[
   ["O SmartScreen avalia a reputação de cada versão. Quando ainda não reconhece um arquivo, pode exibir esse aviso. Por si só, o aviso não significa que o Windows encontrou um vírus.","Por que ainda não assinamos o instalador?","O VeeDuplex é gratuito e de código aberto. Ainda não conseguimos um certificado gratuito de assinatura de código, e o custo de um certificado comercial está fora do orçamento do projeto.","Você pode usar todos os recursos sem doar ou comprar um certificado. Se quiser contribuir, sua doação pode ajudar a pagar a assinatura digital de futuras versões.","O que aparece na tela","Conheça as formas de apoio"],
   ["SmartScreen checks the reputation of each release. It may warn you about a file it does not yet recognize. This warning alone does not mean Windows found a virus.","Why is the installer still unsigned?","VeeDuplex is free and open source. We have not yet obtained a free code signing certificate, and a commercial certificate is beyond our current budget.","You can use every feature without donating or buying a certificate. Optional donations can help us pay to sign future releases.","What you’ll see","Ways to support VeeDuplex"],
   ["SmartScreen evalúa la reputación de cada versión. Puede mostrar este aviso si aún no reconoce un archivo. El aviso por sí solo no significa que Windows haya detectado un virus.","¿Por qué el instalador aún no tiene firma?","VeeDuplex es gratuito y de código abierto. Todavía no conseguimos un certificado gratuito de firma de código y el coste de uno comercial supera el presupuesto del proyecto.","Puedes usar todas las funciones sin donar ni comprar un certificado. Si quieres colaborar, tu donación puede ayudar a pagar la firma digital de futuras versiones.","Qué verás en pantalla","Formas de apoyar el proyecto"]
 ][id]
 const guide=add(left,'details','','guide')
 add(guide,'summary',heading)
 add(guide,'p',meaning)
 const info=document.createElement('aside')
 info.className='signing'
 add(info,'h3',why)
 add(info,'p',cost)
 add(info,'p',optional)
 link(info,help+' ↓','#support')
 add(guide,'strong',check)
 for(const [caption,src] of [[first,'warning.png'],[second,'publisher.png']]){
   add(guide,'p',caption)
   const img=add(guide,'img','')
   img.alt=''
   img.loading='lazy'
   img.src=src
 }
 add(guide,'p',advice)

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
 box.append(info)
}
