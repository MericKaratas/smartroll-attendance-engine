import React, { useState } from 'react'

export default function ForgotPassword(){
  const [username, setUsername] = useState('')
  const [info, setInfo] = useState('')

  const onSubmit = (e) => {
    e.preventDefault()
    if(!username.trim()){
      setInfo('Lütfen kullanıcı adınızı girin.')
      return
    }
    // DEMO: sadece bilgilendirme
    setInfo('Eğer kayıtlıysanız, şifre sıfırlama talimatı e-postanıza gönderilecektir (demo).')
  }

  return (
    <div className="centered">
      <div className="card login-card">
        <h2 style={{margin:0}}>Şifre Sıfırlama</h2>
        <p className="form-note">Kullanıcı adınızı girin; şifre sıfırlama adımlarını iletelim (demo).</p>
        <form className="form" onSubmit={onSubmit}>
          <input
            className="input"
            placeholder="Kullanıcı Adı"
            value={username}
            onChange={e=>setUsername(e.target.value)}
            aria-label="Kullanıcı Adı"
          />
          <button className="btn primary" type="submit">Talep Gönder</button>
        </form>
        {info && <div className="small" style={{marginTop:8}}>{info}</div>}
      </div>
    </div>
  )
}
