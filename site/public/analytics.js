'use strict'
;(() => {
 const key = 'veeduplex.analytics'
 const banner = document.querySelector('#metrics')
 const preferences = document.querySelector('#preferences')
 const language = document.querySelector('#lang')
 const accept = document.querySelector('#accept')
 const decline = document.querySelector('#decline')
 const labels = {
  pt: ['Preferências de cookies','Podemos usar cookies do Google Analytics para medir visitas e downloads? O site funciona mesmo se você recusar.','Recusar','Aceitar'],
  en: ['Cookie preferences','May we use Google Analytics cookies to measure visits and downloads? The site works even if you decline.','Decline','Accept'],
  es: ['Preferencias de cookies','¿Podemos usar cookies de Google Analytics para medir visitas y descargas? El sitio funciona aunque las rechaces.','Rechazar','Aceptar']
 }
 function translate(){
  const [title,message,no,yes] = labels[language.value] || labels.pt
  const [project,privacy,policy,contact] = {
   pt:['Projeto','Privacidade','Política de privacidade','Contato'],
   en:['Project','Privacy','Privacy policy','Contact'],
   es:['Proyecto','Privacidad','Política de privacidad','Contacto']
  }[language.value]
  document.querySelector('#projectTitle').textContent = project
  document.querySelector('#privacyTitle').textContent = privacy
  document.querySelector('#contact').textContent = contact
  document.querySelectorAll('.policy').forEach(a=>{
   a.href = 'privacidade?lang='+language.value
   a.textContent = policy
  })
  preferences.textContent = title
  document.querySelector('#metricsText').textContent = message
  decline.textContent = no
  accept.textContent = yes
 }
 translate()
 language.addEventListener('change',translate)
 let choice
 try { choice = localStorage.getItem(key) } catch {}
 banner.hidden = choice === 'yes' || choice === 'no'
 preferences.onclick = () => { banner.hidden = false; decline.focus() }
 if(location.hash === '#cookies') preferences.click()
 function load(){
  window.dataLayer = window.dataLayer || []
  window.gtag = function(){ window.dataLayer.push(arguments) }
  window.gtag('consent','default',{
   analytics_storage:'granted',ad_storage:'denied',
   ad_user_data:'denied',ad_personalization:'denied'
  })
  window.gtag('set','cookie_domain',location.hostname)
  window.gtag('js',new Date())
  const script = document.createElement('script')
  script.async = true
  script.src = 'https://www.googletagmanager.com/gtm.js?id=GTM-KKXXFNWH'
  document.head.append(script)
 }
 if(choice === 'yes') load()
 function save(next){
  banner.hidden = true
  try { localStorage.setItem(key,next) } catch {}
  if(choice === next) return
  choice = next
  if(next === 'yes') load()
  else if(window.gtag){
   window.gtag('consent','update',{analytics_storage:'denied'})
   for(const item of document.cookie.split(';')){
    const name = item.trim().split('=')[0]
    if(/^_ga($|_VLY4NYETR2$)/.test(name)){
     for(const scope of ['', '; Domain=veeduplex.veelix.com.br']){
      document.cookie = name+'=; Max-Age=0; Path=/'+scope
     }
    }
   }
   location.reload()
  }
 }
 accept.onclick = () => save('yes')
 decline.onclick = () => save('no')
})()
