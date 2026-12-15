// Enable only after all three public assets have been downloaded and verified.
const publicPreview = true
function presentRelease(id) {
 if (!publicPreview) return
 const base='https://github.com/thiagoazevedo86/veeduplex/releases/download/v0.2.1-preview/'
 const [title,setup,zip,notice,policy]=[
  ['Prévia 0.2.1 para Windows 11 x64','Baixar instalador','Versão portátil','Sem assinatura digital. Se o Windows exibir um aviso, interrompa a instalação. Mantenha as proteções ativas.','Privacidade'],
  ['Windows 11 x64 preview 0.2.1','Download installer','Portable version','Unsigned preview. Stop if Windows shows a warning. Keep security protections on.','Privacy'],
  ['Versión preliminar 0.2.1 para Windows 11 x64','Descargar instalador','Versión portátil','Sin firma digital. Si Windows muestra una advertencia, detén la instalación. Mantén activas las protecciones.','Privacidad']
 ][id]
 const action=document.querySelector('.actions .more')
 action.href='#download'
 action.querySelector('span').textContent=['Baixar para Windows','Download for Windows','Descargar para Windows'][id]
 const faq=document.querySelector('#questions details')
 faq.querySelector('p').textContent=notice
 const box=document.querySelector('#download')
 box.hidden=false
 box.replaceChildren()
 const h=document.createElement('h2'),p=document.createElement('p')
 h.textContent=title
 p.textContent=notice
 const signing=document.createElement('p')
 signing.textContent=[
   'Pretendemos usar a SignPath Foundation para assinatura de código. Ainda não há aprovação nem assinatura nesta prévia.',
   'We plan to use the SignPath Foundation for code signing. This preview is unsigned and no approval has been granted.',
   'Planeamos usar SignPath Foundation para la firma de código. Esta versión no tiene firma ni aprobación.'
 ][id]
 box.append(h,p,signing)
 const repo='https://github.com/thiagoazevedo86/veeduplex/'
 for(const [label,url] of [[setup,base+'VeeDuplex-Setup.exe'],[zip,base+'VeeDuplex-Portable.zip'],['SHA-256',base+'SHA256SUMS.txt'],['GitHub',repo+'releases/tag/v0.2.1-preview'],[policy,repo+'blob/v0.2.1-preview/PRIVACY.md'],['Code signing policy',repo+'blob/v0.2.1-preview/SECURITY.md']]){
   const a=document.createElement('a')
   a.href=url
   a.textContent=label
   if(label===setup)a.className='primary'
   box.append(a)
 }
 const jump=document.createElement('a')
 jump.href='#download'
 jump.textContent=title
 faq.append(jump)
}