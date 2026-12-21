'use strict'
const language = new URLSearchParams(location.search).get('lang')
const locale = ['en','es'].includes(language) ? language : 'pt-BR'
document.documentElement.lang = locale
for(const section of document.querySelectorAll('article')){
 section.hidden = section.lang !== locale
 if(!section.hidden) document.title = section.querySelector('h1').textContent + ' · VeeDuplex'
}
document.querySelector('.brand').href = '/?lang='+locale.slice(0,2)
