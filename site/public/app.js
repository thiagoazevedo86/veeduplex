'use strict'
const labels = [
 [
  "Beta para Windows 11",
  "Um ChatGPT.",
  "Vários perfis.",
  "Abra até três janelas do ChatGPT no Windows com uma única instalação. Alterne entre suas contas sem precisar sair de nenhuma delas.",
  "Experimentar demo",
  "Como funciona",
  "Recursos",
  "Perguntas frequentes",
  "Licença MIT",
  "Gratuito",
  "Seus perfis",
  "Reiniciar",
  "Comece em três passos",
  "Cada perfil do seu jeito",
  "Projeto independente, sem afiliação ou endosso da OpenAI.",
  "Criado pela",
  "Editar perfil",
  "Nome do perfil",
  "Salvar na demo",
  "Fechar",
  "Demo interativa. Clique em um perfil para testar.",
  "Pessoal|Trabalho|Estudos|Perfil 4",
  "Aberto · Original|Em segundo plano|Perfil salvo|Aberto",
  "Mostrar|Restaurar|Abrir|Ocultar",
  " na janela principal.| voltou à tela.| abriu em uma nova janela.| continua em segundo plano.",
  "Demonstração iniciada. Teste os outros perfis.",
  "Nome atualizado apenas nesta página.",
  "Ver painel original",
  "Editor de perfil do VeeDuplex",
  "VeeDuplex — Perfis do ChatGPT para Windows"
 ],
 [
  "Windows 11 Beta",
  "One ChatGPT.",
  "More profiles.",
  "Open up to three ChatGPT windows on Windows with one installation. Switch between accounts without signing out.",
  "Try the demo",
  "How it works",
  "Features",
  "FAQ",
  "MIT license",
  "Free",
  "Your profiles",
  "Reset",
  "Get started in three steps",
  "Make each profile yours",
  "Independent project. Not affiliated with or endorsed by OpenAI.",
  "Made by",
  "Edit profile",
  "Profile name",
  "Save in demo",
  "Close",
  "Interactive demo. Try a profile above.",
  "Personal|Work|Study|Profile 4",
  "Open · Original|In background|Saved profile|Open",
  "Show|Restore|Open|Hide",
  " is the main window.| is back on screen.| opened in a new window.| is running in the background.",
  "Demo started. Try the other profiles.",
  "Name changed on this page only.",
  "View original panel",
  "VeeDuplex profile editor",
  "VeeDuplex — ChatGPT profiles for Windows"
 ],
 [
  "Beta para Windows 11",
  "Un ChatGPT.",
  "Varios perfiles.",
  "Abre hasta tres ventanas de ChatGPT en Windows con una sola instalación. Cambia de cuenta sin cerrar sesión.",
  "Probar la demo",
  "Cómo funciona",
  "Funciones",
  "Preguntas frecuentes",
  "Licencia MIT",
  "Gratis",
  "Tus perfiles",
  "Reiniciar",
  "Empieza en tres pasos",
  "Cada perfil a tu manera",
  "Proyecto independiente, sin afiliación ni respaldo de OpenAI.",
  "Creado por",
  "Editar perfil",
  "Nombre del perfil",
  "Guardar en la demo",
  "Cerrar",
  "Demo interactiva. Prueba uno de los perfiles.",
  "Personal|Trabajo|Estudios|Perfil 4",
  "Abierto · Original|En segundo plano|Perfil guardado|Abierto",
  "Mostrar|Restaurar|Abrir|Ocultar",
  " es la ventana principal.| vuelve a estar visible.| se abrió en otra ventana.| sigue en segundo plano.",
  "Demo iniciada. Prueba los demás perfiles.",
  "Nombre actualizado solo en esta página.",
  "Ver panel original",
  "Editor de perfiles de VeeDuplex",
  "VeeDuplex — Perfiles de ChatGPT para Windows"
 ]
]
const text = [
 [
  [
   "Abra o ChatGPT",
   "Inicie o aplicativo oficial da Microsoft Store. Mantenha a primeira janela aberta."
  ],
  [
   "Adicione um perfil",
   "No VeeDuplex, escolha “Adicionar perfil” e entre na outra conta na nova janela do ChatGPT."
  ],
  [
   "Alterne entre janelas",
   "Use o painel ou os atalhos do menu Iniciar para mostrar, restaurar ou abrir cada perfil."
  ],
  [
   "Nomes e cores",
   "Escolha um nome e uma das seis cores para reconhecer cada conta de relance."
  ],
  [
   "Atalhos individuais",
   "Abra o perfil certo pelo menu Iniciar, com seu próprio número e ícone."
  ],
  [
   "Sempre à mão",
   "Feche o painel pelo X e acesse o VeeDuplex pelo ícone perto do relógio."
  ],
  [
   "Já posso baixar o VeeDuplex?",
   "Os downloads estão temporariamente indisponíveis. A demonstração acima simula o painel no navegador e não pede login."
  ],
  [
   "O que preciso para usar o aplicativo?",
   "Windows 11 x64 e o ChatGPT oficial instalado pela Microsoft Store. O VeeDuplex foi projetado para funcionar sem privilégios de administrador."
  ],
  [
   "Posso usar três contas ao mesmo tempo?",
   "Testamos duas contas diferentes com tarefas simultâneas. A terceira janela chegou à tela de login. O uso de três contas autenticadas ao mesmo tempo ainda precisa de validação."
  ],
  [
   "Onde ficam os dados dos perfis?",
   "Os perfis adicionais usam pastas separadas no seu usuário do Windows e podem armazenar credenciais em arquivo. Outros programas do mesmo usuário podem acessar esses dados. Não compartilhe as pastas. A desinstalação preserva os perfis."
  ],
  [
   "E quando o ChatGPT for atualizado?",
   "O VeeDuplex verifica o pacote instalado e pede confirmação para versões mais recentes ainda não testadas. Mudanças no ChatGPT podem impedir a abertura de perfis. Confira a conta antes de trabalhar."
  ]
 ],
 [
  [
   "Open ChatGPT",
   "Launch the official Microsoft Store app and keep the first window open."
  ],
  [
   "Add a profile",
   "Choose “Add profile” in VeeDuplex and sign in to your other account in the new ChatGPT window."
  ],
  [
   "Switch windows",
   "Use the panel or Start menu shortcuts to show, restore or open each profile."
  ],
  [
   "Names and colors",
   "Choose a name and one of six colors to recognize each account at a glance."
  ],
  [
   "Individual shortcuts",
   "Open the right profile from the Start menu with its own number and icon."
  ],
  [
   "Close at hand",
   "Close the panel with X and find VeeDuplex in the system tray."
  ],
  [
   "Can I download VeeDuplex yet?",
   "Downloads are temporarily unavailable. The browser demo simulates the panel and requires no login."
  ],
  [
   "What do I need?",
   "Windows 11 x64 and the official ChatGPT app from Microsoft Store. VeeDuplex is designed to work without administrator privileges."
  ],
  [
   "Can I use three accounts at once?",
   "We tested two accounts running tasks at the same time. The third window reached the sign-in screen. Three simultaneous signed-in accounts still need validation."
  ],
  [
   "Where is my data stored?",
   "Extra profiles use separate folders under your Windows account and can store credentials in files. Other programs running as the same user can access them. Keep these folders private. Uninstalling preserves profiles."
  ],
  [
   "What happens when ChatGPT updates?",
   "VeeDuplex checks the installed package and asks for confirmation on newer untested versions. Changes to ChatGPT may prevent profiles from opening. Check your account before working."
  ]
 ],
 [
  [
   "Abre ChatGPT",
   "Inicia la aplicación oficial de Microsoft Store y mantén abierta la primera ventana."
  ],
  [
   "Añade un perfil",
   "Elige “Añadir perfil” en VeeDuplex e inicia sesión con tu otra cuenta en la nueva ventana de ChatGPT."
  ],
  [
   "Cambia de ventana",
   "Usa el panel o los accesos directos del menú Inicio para mostrar, restaurar o abrir cada perfil."
  ],
  [
   "Nombres y colores",
   "Elige un nombre y uno de los seis colores para reconocer cada cuenta de un vistazo."
  ],
  [
   "Accesos individuales",
   "Abre el perfil correcto desde el menú Inicio con su propio número e icono."
  ],
  [
   "Siempre a mano",
   "Cierra el panel con la X y encuentra VeeDuplex junto al reloj."
  ],
  [
   "¿Ya puedo descargar VeeDuplex?",
   "Las descargas están temporalmente suspendidas. La demo simula el panel en el navegador sin iniciar sesión."
  ],
  [
   "¿Qué necesito para usar la aplicación?",
   "Windows 11 x64 y la aplicación oficial de ChatGPT de Microsoft Store. VeeDuplex está diseñado para funcionar sin permisos de administrador."
  ],
  [
   "¿Puedo usar tres cuentas a la vez?",
   "Probamos dos cuentas con tareas simultáneas. La tercera ventana llegó a la pantalla de inicio de sesión. Aún falta validar tres cuentas conectadas a la vez."
  ],
  [
   "¿Dónde se guardan los datos?",
   "Los perfiles adicionales usan carpetas separadas de tu usuario de Windows y pueden guardar credenciales en archivos. Otros programas del mismo usuario pueden acceder a ellos. Mantén las carpetas privadas. La desinstalación conserva los perfiles."
  ],
  [
   "¿Qué pasa cuando se actualiza ChatGPT?",
   "VeeDuplex comprueba el paquete instalado y solicita confirmación para versiones nuevas sin probar. Los cambios de ChatGPT pueden impedir abrir perfiles. Comprueba tu cuenta antes de trabajar."
  ]
 ]
]
const paths={
 globe:'<circle cx="12" cy="12" r="10"/><ellipse cx="12" cy="12" rx="4" ry="10"/><path d="M2 12h20"/>',
 chevron:'M5 9l7 7 7-7',external:'M6 18 18 6M7 6h11v11',down:'M12 3v17m-7-7 7 7 7-7',menu:'M3 6h18M3 12h18M3 18h18',
 minus:'M4 12h16',square:'M5 5h14v14H5z',close:'M5 5l14 14M5 19 19 5',
 play:'<path fill="currentColor" d="M6 4Q6 2 8 3L21 11Q22 12 21 13L8 21Q6 22 6 20Z"/>',
 windows:'<path fill="currentColor" stroke="none" d="M1 1h10v10H1zM13 1h10v10H13zM1 13h10v10H1zM13 13h10v10H13z"/>',
 refresh:'M20 5v6h-6M4 19v-6h6M20 11a8 8 0 0 0-15-3M4 13a8 8 0 0 0 15 3',
 mouse:'M4 3l6 18 3-8 8-3zM13 13l7 7',edit:'M4 16 17 3l4 4-13 13-5 1zM14 6l4 4',
 screen:'M3 4h18v13H3zM12 17v4m-4 0h8',plus:'<circle cx="9" cy="7" r="4"/><path d="M2 21v-2q0-5 7-5 4 0 5 2M19 9v6m-3-3h6"/>',
 stack:'M8 3h13v13h-4M3 8h13v13H3z',shortcut:'M10 4h10v10M20 4 5 19M5 11v8h8',tray:'M3 6h18v13H3zM3 15h18M15 10l2 2 2-2'
}
function icon(k){
 const p=paths[k]
 return '<svg viewBox="0 0 24 24" aria-hidden="true" stroke="currentColor" fill="none" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">'+(p.startsWith('<')?p:'<path d="'+p+'"/>')+'</svg>'
}
const $=q=>document.querySelector(q)
document.querySelectorAll('[data-i]').forEach(el=>el.innerHTML=icon(el.dataset.i))
const keys='preview title accent lead demo how features faq mit free profiles reset steps featureTitle legal made edit name save close hint names status actions messages started updated original alt page'.split(' ')
let t, names=[],states=[0,1,2,2],editing=0
const languages=['pt','en','es']
const choice=new URL(location.href).searchParams.get('lang')
const lang=$('#lang')
lang.value=languages.includes(choice)?choice:'pt'
function render(message=t.hint){
 $('#rows').replaceChildren()
 states.forEach((state,i)=>{
   const row=document.createElement('div')
   row.className='profile'
   row.style.setProperty('--t',['#345dd0','#7349de','#078778','#ad3067'][i])
   row.innerHTML='<span class="num">0'+(i+1)+'</span><div class="details"><div class="pname"><span></span><button>'+icon('edit')+'</button></div><div class="status s'+state+'">'+t.status[state]+'</div></div><button class="act '+(state===1?'active':'')+'">'+t.actions[state]+'</button>'
   const name=names[i]||t.names[i]
   row.querySelector('.pname span').textContent=name
   const pen=row.querySelector('.pname button')
   pen.setAttribute('aria-label',t.edit+' '+name)
   pen.onclick=()=>{editing=i;$('#name').value=name;$('#editor').showModal();$('#name').select()}
   row.querySelector('.act').onclick=()=>activate(i)
   $('#rows').append(row)
 })
 $('#notice').textContent=message
}
function activate(i,start=false){
 const prev=states[i]
 if(i)states[i]=prev===3?1:3
 render(start?t.started:(names[i]||t.names[i])+t.messages[prev])
 const row=$('#rows').children[i]
 row.classList.add('flash')
 row.querySelector('.act').focus({preventScroll:true})
}
// Enable only after the maintainer has verified the public payout profile.
const sponsorsEnabled=false
function support(id){
 const [demo,link,title,description,give,star]=[
  ['Prévia 0.2.4 · 3 perfis na versão 0.2.3','Apoiar','Apoie o VeeDuplex','O VeeDuplex é gratuito. Uma estrela no GitHub ajuda outras pessoas a encontrar o projeto.','Apoiar pelo GitHub Sponsors','Dar uma estrela no GitHub'],
  ['0.2.4 preview · 3 profiles in 0.2.3','Support','Support VeeDuplex','VeeDuplex is free. A star on GitHub helps others discover the project.','Support via GitHub Sponsors','Star on GitHub'],
  ['Avance de 0.2.4 · 3 perfiles en 0.2.3','Apoyar','Apoya VeeDuplex','VeeDuplex es gratuito. Una estrella en GitHub ayuda a otras personas a descubrir el proyecto.','Apoyar con GitHub Sponsors','Dar una estrella en GitHub']
 ][id]
 $('#demoVersion').textContent=demo
 $('#supportLink').textContent=link
 $('#supportTitle').textContent=title
 $('#supportText').textContent=description
 $('#star').textContent=star+' ↗'
 if(sponsorsEnabled){
  $('#give').href='https://github.com/sponsors/thiagoazevedo86'
  $('#give').textContent=give+' ↗'
  $('#give').hidden=false
 }
}
function translate(){
 const id=languages.indexOf(lang.value)
 support(id)
 t=Object.fromEntries(keys.map((k,i)=>[k,labels[id][i]]))
 for(const k of ['names','status','actions','messages'])t[k]=t[k].split('|')
 document.documentElement.lang=['pt-BR','en','es'][id]
 document.title=t.page.replace('VeeDuplex','VeeDuplex Beta')
 document.querySelectorAll('[data-t]').forEach(el=>el.textContent=t[el.dataset.t])
 $('#shot').src='personalizar'+(id?'-'+lang.value:'')+'.png'
 $('#shot').alt=t.alt
 $('#close').setAttribute('aria-label',t.close)
 for(const target of ['#steps','#tools','#questions'])$(target).replaceChildren()
 text[id].forEach(([heading,body],i)=>{
   const symbol=['screen','plus','stack','edit','shortcut','tray'][i]
   if(i<3)$('#steps').insertAdjacentHTML('beforeend','<article class="card"><i>'+icon(symbol)+'</i><b>0'+(i+1)+'</b><h3>'+heading+'</h3><p>'+body+'</p></article>')
   else if(i<6)$('#tools').insertAdjacentHTML('beforeend','<div class="tool"><i>'+icon(symbol)+'</i><div><h3>'+heading+'</h3><p>'+body+'</p></div></div>')
   else $('#questions').insertAdjacentHTML('beforeend','<details><summary>'+heading+'</summary><p>'+body+'</p></details>')
 })
 presentRelease(id)
 render()
}
lang.onchange=()=>{let u=new URL(location.href);u.searchParams.set('lang',lang.value);history.replaceState(null,'',u);translate()}
$('#reset').onclick=()=>{names=[];states=[0,1,2,2];render()}
$('#start').onclick=()=>{states=[0,1,2,2];activate(1,true);$('#demo').scrollIntoView({block:'nearest'})}
$('#edit').onsubmit=e=>{e.preventDefault();let n=$('#name').value.trim();if(!n)return;names[editing]=n;$('#editor').close();render(t.updated);$('#rows').children[editing].querySelector('button').focus({preventScroll:true})}
$('#close').onclick=()=>$('#editor').close()
function menu(open){$('#nav').classList.toggle('open',open);$('.burger').setAttribute('aria-expanded',String(open))}
$('.burger').onclick=()=>menu(!$('#nav').classList.contains('open'))
document.addEventListener('click',e=>{if(!e.target.closest('.burger'))menu(false)})
document.addEventListener('keydown',e=>{if(e.key==='Escape')menu(false)})
translate()

function switchShot(panel){
 const suffix=lang.value==='pt'?'':'-'+lang.value
 $('#shot').src=(panel?'painel':'personalizar')+suffix+'.png'
 $('#shot').alt=panel?'VeeDuplex · '+t.profiles:t.alt
 $('#alternate').textContent=panel?['Ver editor de perfil','View profile editor','Ver editor de perfil'][languages.indexOf(lang.value)]:t.original
 $('#alternate').onclick=()=>switchShot(!panel)
}
lang.addEventListener('change',()=>switchShot(false))
switchShot(false)