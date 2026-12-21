// Run offline in CI. The optional network checks never execute downloaded files.
import assert from 'node:assert/strict'
import { createHash } from 'node:crypto'
import { readFileSync, readdirSync } from 'node:fs'
import { Script, runInNewContext } from 'node:vm'

const dir = new URL('public/', import.meta.url)
const read = name => readFileSync(new URL(name, dir))
const hash = bytes => createHash('sha256').update(bytes).digest('hex')
const html = read('index.html').toString()
const app = read('app.js').toString()
const privacy = read('privacidade.html').toString()
const media = JSON.parse(readFileSync(new URL('media.json', import.meta.url)))
const assets = ['index.html','style.css','app.js','release.js','analytics.js','privacy.js',
  'privacidade.html','profiles.png','publisher.png','warning.png','share.jpg','icon.png',
  'sans.woff2','OFL.txt','vale.webp']
for (const [lang, suffix] of [['pt-BR',''],['en','-en'],['es','-es']]) {
  assert(privacy.includes('<article lang="'+lang+'"'))
  for (const name of ['launch'+suffix+'.mp4','poster'+suffix+'.webp']) {
    assert.equal(hash(read(name)), media[name], 'Missing or changed media: '+name)
    assets.push(name)
  }
  assets.push('painel'+suffix+'.png','personalizar'+suffix+'.png')
}
for (const name of assets) {
  assert(read(name).length > 0, name)
  if (name.endsWith('.js')) new Script(read(name).toString(), {filename:name})
}
for (const name of readdirSync(dir)) {
  assert(assets.includes(name) || ['.vercel','.gitignore','.vercelignore','vercel.json'].includes(name),
    'Review unexpected public file: '+name)
}
for (const part of ['<video ','id="watch"','id="give"','id="headerSupport"','id="metrics"',
  'id="download"','profiles.png','share.jpg','analytics.js','app.js','release.js']) assert(html.includes(part),part)
for (const part of ["'launch'+suffix+'.mp4'", "'poster'+suffix+'.webp'",'video.play()', 'presentRelease(id)', 'releaseVersion']) assert(app.includes(part),part)
assert(privacy.includes('privacy.js'))
assert(read('vercel.json').toString().includes("media-src 'self'"))
const code = read('release.js').toString()
const {version, files, labels} = runInNewContext(code+'\n;({version:releaseVersion,files:releaseFiles,labels:releaseLabels})',{}, {timeout:1000})
assert.match(version,/^\d+\.\d+\.\d+$/)
assert.equal(labels.length,3)
for (const row of labels) assert(row[1].includes(version) && row.length === 17)
assert.equal(files.length,2)
assert.equal(files[0][0],'VeeDuplex-Setup.exe')
assert.equal(files[1][0],'VeeDuplex-Portable.zip')
for (const [,size,digest] of files) {
  assert(Number.isSafeInteger(size) && size>0)
  assert.match(digest,/^[a-f0-9]{64}$/)
}
for (const part of ['warning.png','publisher.png','SHA256SUMS.txt','releases/download/v','crypto.subtle.digest']) assert(code.includes(part),part)
console.log('PASS site, 3 languages, pinned video and poster hashes, download metadata', version)

async function get(url) {
  const res = await fetch(url, {signal:AbortSignal.timeout(60000)})
  assert.equal(res.status,200,url)
  return Buffer.from(await res.arrayBuffer())
}
if (process.argv.includes('--downloads')) {
  const base='https://github.com/thiagoazevedo86/veeduplex/releases/download/v'+version+'-preview/'
  const sums=(await get(base+'SHA256SUMS.txt')).toString().trim().split(/\r?\n/)
  for (const [name,size,digest] of files) {
    const bytes=await get(base+name)
    assert.equal(bytes.length,size,name)
    assert.equal(hash(bytes),digest,name)
    assert(sums.includes(digest.toUpperCase()+'  '+name),name)
  }
  console.log('PASS both GitHub downloads and SHA256SUMS.txt')
}
if (process.argv.includes('--live')) {
  for (const name of assets) {
    const path=name==='index.html'?'':name==='privacidade.html'?'privacidade':name
    const bytes=await get('https://veeduplex.veelix.com.br/'+path)
    assert.equal(hash(bytes),hash(read(name)),name)
  }
  console.log('PASS production matches all',assets.length,'public files')
}
