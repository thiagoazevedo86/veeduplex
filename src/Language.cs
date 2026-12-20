using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Globalization;

partial class Duplex {
    static readonly string[] Codes={"pt","en","es"};
    static readonly string LanguagePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VeeDuplex.UI","language.txt");
    static int locale;
    static readonly Dictionary<string,string[]> Copy=new Dictionary<string,string[]>{
        {"about", new[]{"Sobre","About","Acerca de"}},
        {"by", new[]{"Criado por Thiago Azevedo na Veelix.","Created by Thiago Azevedo at Veelix.","Creado por Thiago Azevedo en Veelix."}},
        {"manual", new[]{"Verifique se há uma versão nova no GitHub.","Check GitHub for a newer version.","Busca una versión nueva en GitHub."}},
        {"installUpdate", new[]{"Instalar atualização · {0}","Install update · {0}","Instalar actualización · {0}"}},
        {"zipUpdate", new[]{"Baixar ZIP portátil · {0}","Download portable ZIP · {0}","Descargar ZIP portátil · {0}"}},
        {"zipHint", new[]{"Extraia o ZIP em uma nova pasta. Feche apenas o VeeDuplex antes de abrir a nova versão.","Extract to a new folder. Close only VeeDuplex before starting the new version.","Extrae el ZIP en otra carpeta. Cierra solo VeeDuplex antes de abrir la nueva versión."}},
        {"installHint", new[]{"Beta sem assinatura. Vamos verificar o download, abrir o instalador e fechar só o VeeDuplex. O ChatGPT fica aberto. Pare se o Windows alertar.","Unsigned beta. We’ll verify the download, open setup and close only VeeDuplex. ChatGPT stays open. Stop if Windows warns you.","Beta sin firma. Verificaremos la descarga, abriremos el instalador y cerraremos solo VeeDuplex. ChatGPT seguirá abierto. Detente si Windows muestra una alerta."}},
        {"downloading", new[]{"Baixando o instalador · {0}%","Downloading setup · {0}%","Descargando el instalador · {0}%"}},
        {"verifying", new[]{"Conferindo integridade e versão…","Checking integrity and version…","Comprobando integridad y versión…"}},
        {"handoff", new[]{"Abrindo o instalador do Windows…","Opening Windows setup…","Abriendo el instalador de Windows…"}},
        {"canceling", new[]{"Cancelando o download…","Canceling download…","Cancelando la descarga…"}},
        {"canceled", new[]{"Atualização cancelada. Sua versão foi mantida.","Update canceled. Your version is unchanged.","Actualización cancelada. Tu versión no cambió."}},
        {"installFailed", new[]{"Não foi possível abrir o instalador. Confira a versão no GitHub e mantenha as proteções do Windows ativas.","Could not open setup. Check the release on GitHub and keep Windows protections enabled.","No se pudo abrir el instalador. Revisa la versión en GitHub y mantén activas las protecciones de Windows."}},
        {"updates", new[]{"Verificar atualizações","Check for updates","Buscar actualizaciones"}},
        {"downloads", new[]{"Ver versões no GitHub","View releases on GitHub","Ver versiones en GitHub"}},
        {"available", new[]{"VeeDuplex {0} disponível no GitHub.","VeeDuplex {0} is available on GitHub.","VeeDuplex {0} disponible en GitHub."}},
        {"current", new[]{"VeeDuplex atualizado.","VeeDuplex is up to date.","VeeDuplex está actualizado."}},
        {"offline", new[]{"Não foi possível verificar. Tente novamente.","Could not check for updates. Try again.","No se pudo comprobar. Inténtalo de nuevo."}},
        {"resetConsent", new[]{"Voltar a pedir confirmação do ChatGPT","Ask about ChatGPT updates again","Volver a preguntar por cambios en ChatGPT"}},
        {"cleared", new[]{"Preferência redefinida.","Preference reset.","Preferencia restablecida."}},
        {"preferenceError", new[]{"Não foi possível salvar a preferência.","Could not save preference.","No se pudo guardar la preferencia."}},
        {"remember", new[]{"Lembrar para este pacote e futuras versões que passarem nas verificações. Desfaça em Sobre.","Remember for this package and later versions that pass checks. Reset in About.","Recordar para esta y futuras versiones verificadas. Se revoca en «Acerca de»."}},
        {"recover", new[]{"Arquivar a tentativa interrompida? O perfil continuará fechado e os dados serão mantidos.","Archive the interrupted attempt? The profile will stay closed and its data will be kept.","¿Archivar el intento interrumpido? El perfil seguirá cerrado y se conservarán sus datos."}},
        {"recoverAction", new[]{"Recuperar","Recover","Recuperar"}},
        {"pendingRow", new[]{"Abertura pendente","Launch pending","Apertura pendiente"}},
        {"pendingHint", new[]{"{0} tem uma abertura pendente. Se persistir após 2 minutos, use Recuperar.","{0} has a pending launch. If it persists after 2 minutes, select Recover.","{0} tiene una apertura pendiente. Si persiste tras 2 minutos, pulsa Recuperar."}},
        {"unsafeRecovery", new[]{"Não foi possível confirmar a recuperação de {0}. Atualize a lista. Não apague arquivos.","Could not verify recovery for {0}. Refresh the list. Keep all files.","No se pudo verificar la recuperación de {0}. Actualiza la lista. Conserva los archivos."}},
        {"blockedHint", new[]{"Não foi possível verificar {0}. Atualize a lista.","Could not verify {0}. Refresh the list.","No se pudo verificar {0}. Actualiza la lista."}},
        {"timeout", new[]{"A consulta demorou demais. Atualize a lista.","Window check timed out. Refresh the list.","Se agotó el tiempo de consulta. Actualiza la lista."}},
        {"recovered", new[]{"Registro arquivado. Confira o perfil antes de abrir.","Record archived. Check the profile before opening.","Registro archivado. Comprueba el perfil antes de abrir."}},
        {"legacy", new[]{"Outra versão do VeeDuplex está em execução. Encerre apenas o VeeDuplex perto do relógio e tente novamente.","Another VeeDuplex version is running. Exit only VeeDuplex from the tray and retry.","Otra versión de VeeDuplex está abierta. Cierra solo VeeDuplex junto al reloj y vuelve a intentarlo."}},
        {"repair", new[]{"Rever {0} atalho(s) antigo(s) para a instalação atual? Uma cópia será guardada em VeeDuplex.Backups nos dados locais.","Update {0} old shortcut(s) to this installation? Copies will be kept in VeeDuplex.Backups in local app data.","¿Revisar {0} acceso(s) antiguo(s) a esta instalación? Se guardarán copias en VeeDuplex.Backups en los datos locales."}},
        {"repairError", new[]{"Não foi possível concluir a revisão dos atalhos.","Could not finish checking shortcuts.","No se pudo completar la revisión de accesos."}},
        {"main", new[]{"Principal","Main","Principal"}},
        {"two", new[]{"Perfil 2","Profile 2","Perfil 2"}},
        {"four", new[]{"Perfil 4","Profile 4","Perfil 4"}},
        {"support", new[]{"Apoiar no GitHub Sponsors","Support via GitHub Sponsors","Apoyar en GitHub Sponsors"}},
        {"fourth", new[]{"Use Adicionar perfil para abrir a quarta janela.","Select Add profile to open a fourth window.","Selecciona Añadir perfil para abrir la cuarta ventana."}},
        {"three", new[]{"Perfil 3","Profile 3","Perfil 3"}},
        {"profiles", new[]{"Seus perfis","Your profiles","Tus perfiles"}},
        {"refresh", new[]{"Atualizar lista","Refresh list","Actualizar lista"}},
        {"hide", new[]{"Ocultar","Hide","Ocultar"}},
        {"trayHint", new[]{"O X mantém o VeeDuplex perto do relógio.","Closing this panel keeps VeeDuplex in the tray.","Al cerrar, VeeDuplex sigue junto al reloj."}},
        {"editHint", new[]{"Use o lápis para mudar nome, cor e atalho.","Use the pencil to change a name, color or shortcut.","Usa el lápiz para cambiar el nombre, el color o el acceso directo."}},
        {"add", new[]{"+   Adicionar perfil","+   Add profile","+   Añadir perfil"}},
        {"question", new[]{"Abrir uma nova janela para fazer login no ChatGPT?\n\nO aplicativo poderá guardar credenciais em arquivo neste computador. Os perfis usam o mesmo usuário do Windows. Confira se sua organização permite esse uso.\n\nFaça login somente no aplicativo oficial.","Open a new window to sign in to ChatGPT?\n\nThe app may save credentials in a file on this computer. Profiles share the same Windows user. Check that your organization allows this.\n\nOnly sign in through the official app.","¿Abrir una ventana nueva para iniciar sesión en ChatGPT?\n\nLa aplicación puede guardar credenciales en un archivo en este equipo. Los perfiles comparten el mismo usuario de Windows. Comprueba que tu organización lo permite.\n\nInicia sesión solo en la aplicación oficial."}},
        {"create", new[]{"Criar perfil ","Create profile ","Crear perfil "}},
        {"restore", new[]{"Restaurar","Restore","Restaurar"}},
        {"show", new[]{"Mostrar","Show","Mostrar"}},
        {"open", new[]{"Abrir","Open","Abrir"}},
        {"editTip", new[]{"Nome, cor e atalho","Name, color and shortcut","Nombre, color y acceso directo"}},
        {"customize", new[]{"Personalizar ","Customize ","Personalizar "}},
        {"checking", new[]{"Verificando…","Checking…","Verificando…"}},
        {"unverified", new[]{"Não verificada","Unverified","Sin verificar"}},
        {"background", new[]{"Em segundo plano","In the background","En segundo plano"}},
        {"saved", new[]{"Perfil salvo","Saved profile","Perfil guardado"}},
        {"original", new[]{"Aberta · Original","Open · Original","Abierta · Original"}},
        {"visible", new[]{"Aberta","Open","Abierta"}},
        {"retryStatus", new[]{"O Windows ainda não confirmou todas as janelas. Nova consulta em {0} s.","Waiting for window details. Checking again in {0} s.","Windows aún no ha confirmado todas las ventanas. Nueva consulta en {0} s."}},
        {"waitingOriginal", new[]{"Abra ou mostre o ChatGPT original. Nova consulta em {0} s.","Open or show the original ChatGPT window. Checking again in {0} s.","Abre o muestra la ventana original de ChatGPT. Nueva consulta en {0} s."}},
        {"checkingAll", new[]{"Conferindo as janelas…","Checking windows…","Verificando las ventanas…"}},
        {"locating", new[]{"Localizando ","Finding ","Buscando "}},
        {"selected", new[]{"Janela selecionada.","Window selected.","Ventana seleccionada."}},
        {"focus", new[]{"O Windows manteve o foco atual. Use Alt + Tab para alternar.","Windows kept the current window in front. Use Alt + Tab to switch.","Windows mantuvo la ventana actual en primer plano. Usa Alt + Tab para cambiar."}},
        {"unconfirmed", new[]{"Não foi possível confirmar a abertura. Confira as janelas antes de entrar.","Couldn’t confirm that the window opened. Check your windows before signing in.","No se pudo confirmar la apertura. Revisa las ventanas antes de iniciar sesión."}},
        {"ready", new[]{"Janela aberta. Confira a conta no ChatGPT antes de começar.","Window open. Check your ChatGPT account before you start.","Ventana abierta. Comprueba tu cuenta de ChatGPT antes de empezar."}},
        {"first", new[]{"Adicione um perfil para entrar com outra conta na nova janela.","Add a profile to sign in with another account in a new window.","Añade un perfil para iniciar sesión con otra cuenta en una ventana nueva."}},
        {"third", new[]{"Use Adicionar perfil para abrir uma terceira janela.","Select Add profile to open a third window.","Selecciona Añadir perfil para abrir una tercera ventana."}},
        {"tip", new[]{"Janelas abertas · {0}     Em segundo plano · {1}","Open windows · {0}     In background · {1}","Ventanas abiertas · {0}     En segundo plano · {1}"}},
        {"nextStep", new[]{"Antes de abrir o instalador, vamos conferir a integridade e a versão do arquivo. O ChatGPT continuará aberto.","We’ll check the file’s integrity and version before opening setup. ChatGPT will stay open.","Comprobaremos la integridad y la versión del archivo antes de abrir el instalador. ChatGPT seguirá abierto."}},
        {"updateTitle", new[]{"Atualizações","Updates","Actualizaciones"}},
        {"trayHelp", new[]{"Clique com o botão direito no ícone perto do relógio para escolher um perfil.","Right-click the tray icon to choose a profile.","Haz clic derecho en el icono junto al reloj para elegir un perfil."}},
        {"needOriginal", new[]{"Abra o ChatGPT pelo menu Iniciar e clique em Atualizar lista.","Open ChatGPT from the Start menu, then select Refresh list.","Abre ChatGPT desde el menú Inicio y selecciona Actualizar lista."}},
        {"unsupported", new[]{"Pacote incompatível. Verifique a instalação oficial do ChatGPT na Microsoft Store.","Incompatible package. Check your official ChatGPT installation in Microsoft Store.","Paquete incompatible. Comprueba tu instalación oficial de ChatGPT en Microsoft Store."}},
        {"standardUser", new[]{"Abra sem executar como administrador.","Run as a standard user.","Ejecuta sin permisos de administrador."}},
        {"noLaunch", new[]{"Abertura cancelada. Nenhum perfil foi iniciado.","Canceled. No profile started.","Se canceló la apertura. No se inició ningún perfil."}},
        {"newBuild", new[]{"ChatGPT {0} ainda não foi testado. A atualização pode misturar sessões. Confira a conta antes de trabalhar e pare se aparecer a conta errada.\n\nPermitir a abertura de perfis extras com este pacote?","ChatGPT {0} is untested. This update may mix sessions. Check your account before working and stop if the wrong account appears.\n\nAllow extra profiles on this package?","ChatGPT {0} aún no se ha probado. Esta actualización podría mezclar sesiones. Comprueba la cuenta antes de trabajar y detente si aparece otra cuenta.\n\n¿Permitir perfiles adicionales con este paquete?"}},
        {"pending", new[]{"Abertura ainda não confirmada. Aguarde e clique em Atualizar lista. Não apague os perfis.","A window is still opening. Wait and select Refresh list. Keep your profiles intact.","Apertura pendiente. Espera y pulsa Actualizar lista. No borres los perfiles."}},
        {"blocked", new[]{"Não consegui conferir os perfis. Mantenha o ChatGPT original aberto e clique em Atualizar lista.","Couldn’t verify profiles. Keep the original ChatGPT window open and select Refresh list.","No se pudieron verificar los perfiles. Mantén abierta la ventana original de ChatGPT y selecciona Actualizar lista."}},
        {"finishEdit", new[]{"Salve ou cancele a edição antes de mudar de perfil.","Save or cancel your changes before switching profiles.","Guarda o cancela los cambios antes de cambiar de perfil."}},
        {"trayTitle", new[]{"VeeDuplex • Seus perfis","VeeDuplex • Your profiles","VeeDuplex • Tus perfiles"}},
        {"manage", new[]{"Gerenciar perfis","Manage profiles","Gestionar perfiles"}},
        {"exit", new[]{"Sair do VeeDuplex","Quit VeeDuplex","Salir de VeeDuplex"}},
        {"finish", new[]{"Conclua a operação atual antes de sair.","Finish the current action before quitting.","Termina la operación actual antes de salir."}},
        {"personal", new[]{"Pessoal","Personal","Personal"}},
        {"study", new[]{"Estudos","Study","Estudios"}},
        {"blue", new[]{"Azul","Blue","Azul"}},
        {"purple", new[]{"Violeta","Violet","Violeta"}},
        {"green", new[]{"Verde","Green","Verde"}},
        {"orange", new[]{"Laranja","Orange","Naranja"}},
        {"pink", new[]{"Rosa","Pink","Rosa"}},
        {"graphite", new[]{"Grafite","Graphite","Grafito"}},
        {"name", new[]{"Nome do perfil","Profile name","Nombre del perfil"}},
        {"color", new[]{"Cor de identificação","Profile color","Color del perfil"}},
        {"chosen", new[]{"Selecionada","Selected","Seleccionado"}},
        {"shortcut", new[]{"Criar atalho no menu Iniciar","Create a Start menu shortcut","Crear acceso directo en el menú Inicio"}},
        {"updateShortcut", new[]{"O atalho no menu Iniciar será atualizado.","The Start menu shortcut will be updated.","Se actualizará el acceso directo del menú Inicio."}},
        {"discarded", new[]{"As alterações foram descartadas.","Changes discarded.","Se descartaron los cambios."}},
        {"save", new[]{"Salvar","Save","Guardar"}},
        {"invalid", new[]{"Use até 24 letras, números, espaços, pontos, traços ou parênteses.","Use up to 24 letters, numbers, spaces, periods, dashes or parentheses.","Usa hasta 24 letras, números, espacios, puntos, guiones o paréntesis."}},
        {"duplicate", new[]{"Esse nome já identifica outro perfil.","Another profile already uses that name.","Otro perfil ya tiene ese nombre."}},
        {"saveError", new[]{"Não foi possível salvar o perfil neste computador.","Couldn’t save the profile on this computer.","No se pudo guardar el perfil en este equipo."}},
        {"search", new[]{"Salvo. Procure por “VeeDuplex ","Saved. Search for “VeeDuplex ","Guardado. Busca «VeeDuplex "}},
        {"searchEnd", new[]{"” no menu Iniciar.","” in the Start menu.","» en el menú Inicio."}},
        {"customized", new[]{"Perfil personalizado neste computador.","Profile saved on this computer.","Perfil guardado en este equipo."}},
        {"shortcutError", new[]{"Perfil salvo. Não foi possível atualizar o atalho no menu Iniciar.","Profile saved. Couldn’t update the Start menu shortcut.","Perfil guardado. No se pudo actualizar el acceso directo del menú Inicio."}},
        {"cancel", new[]{"Cancelar","Cancel","Cancelar"}},
        {"edit", new[]{"Editar perfil ","Edit profile ","Editar perfil "}},
        {"local", new[]{"O nome e a cor identificam seu perfil neste computador.","The name and color identify this profile on this computer.","El nombre y el color identifican tu perfil en este equipo."}},
        {"unchanged", new[]{"Sua conta e o login no ChatGPT continuam iguais.","Your ChatGPT account and sign-in stay the same.","Tu cuenta y tu sesión de ChatGPT no cambian."}},
        {"theme", new[]{"Aparência","Appearance","Apariencia"}},
        {"system", new[]{"Usar tema do Windows","Use Windows theme","Usar tema de Windows"}},
        {"light", new[]{"Claro","Light","Claro"}},
        {"dark", new[]{"Escuro","Dark","Oscuro"}},
        {"themeError", new[]{"Não foi possível salvar a aparência.","Could not save appearance.","No se pudo guardar la apariencia."}},
        {"language", new[]{"Idioma","Language","Idioma"}},
        {"languageError", new[]{"Não foi possível salvar o idioma.","Couldn’t save the language setting.","No se pudo guardar el idioma."}},
        {"switchLanguage", new[]{"Idioma atualizado.","Language updated.","Idioma actualizado."}},
        {"confirm", new[]{"Criar perfil","Create profile","Crear perfil"}},
    };
    static string T(string key){return Copy[key][locale];}
    readonly bool[] customNames=new bool[ProfileStore.Last];
    Button language;
    static readonly string[] languages={"Português","English","Español"};
    Button hide;
    TextBlock tip;
    static void InitLanguage(string[] args){
        string code=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        if(args.Length>0 && args[0].StartsWith("--preview"))code=args.Length==3?args[2]:"pt";
        else try{
            if(SafeSettings()&&File.Exists(LanguagePath)&&new FileInfo(LanguagePath).Length<=8&&
               (File.GetAttributes(LanguagePath)&FileAttributes.ReparsePoint)==0){
                string previous=File.ReadAllText(LanguagePath).Trim();
                if(Array.IndexOf(Codes,previous)>=0)code=previous;
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
        locale=Array.IndexOf(Codes,code);if(locale<0)locale=1;
    }
    void InstallLanguage(DockPanel head){
        language=Btn(languages[locale]+"   ▾",false,()=>{
            var menu=Flyout(language);
            for(int i=0;i<languages.Length;i++){
                int n=i;
                var option=new MenuItem{Header=languages[i],IsChecked=locale==i};
                option.Click+=(o,e)=>ChangeLanguage(n);
                menu.Items.Add(option);
            }
            menu.IsOpen=true;
        });
        language.Margin=new Thickness(0,0,8,0);
        language.Background=Ink("surface");
        AutomationProperties.SetName(language,T("language"));language.ToolTip=T("language");
        Right(head,language);
    }
    void ChangeLanguage(int n){

            if(n<0||n==locale)return;
            try{
                if(!SafeSettings())throw new IOException();
                SafeDir(Settings);
                string tmp=Path.Combine(Settings,Guid.NewGuid().ToString("N")+".tmp");
                using(var w=new StreamWriter(new FileStream(tmp,FileMode.CreateNew))) w.Write(Codes[n]);
                if(File.Exists(LanguagePath)){
                    if((File.GetAttributes(LanguagePath)&FileAttributes.ReparsePoint)!=0)throw new IOException();
                    File.Replace(tmp,LanguagePath,null);
                }else File.Move(tmp,LanguagePath);
            }catch(Exception){Note(T("languageError"),true);return;}
            locale=n;AppearanceLabel();language.Content=languages[n]+"   ▾";
            for(int i=0;i<names.Length;i++)if(!customNames[i])names[i]=T(i==0?"main":i==1?"two":i==2?"three":"four");
            aboutButton.Content=T("about");refresh.Content=T("refresh");hide.Content=T("hide");tip.Text=T("trayHint");tip.ToolTip=T("trayHelp");
            if(tray!=null)tray.Text=T("trayTitle");
            AutomationProperties.SetName(language,T("language"));language.ToolTip=T("language");
            Render();Note(T("switchLanguage"));
            if(!working)Run(0,"Status");
    }
    bool ConfirmCreate(int slot){
        var dlg=new Window{Owner=example?null:this,Title=T("create")+slot,WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Width=408,SizeToContent=SizeToContent.Height,Background=Background,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false};
        dlg.SourceInitialized+=(s,e)=>Caption(dlg);
        var box=new StackPanel{Margin=new Thickness(22)};
        var title=Text(T("create")+slot,19,"151C36",true);
        title.Margin=new Thickness(0,0,0,12);
        box.Children.Add(title);
        var info=Text(T("question"),14,"233052");info.TextWrapping=TextWrapping.Wrap;info.TextTrimming=TextTrimming.None;
        box.Children.Add(info);
        var buttons=new DockPanel{Margin=new Thickness(0,20,0,0)};
        var ok=Btn(T("confirm"),true,()=>dlg.DialogResult=true);
        var cancel=Btn(T("cancel"),false,()=>dlg.DialogResult=false);
        cancel.IsCancel=true;cancel.IsDefault=true;cancel.HorizontalAlignment=HorizontalAlignment.Left;
        Right(buttons,ok);buttons.Children.Add(cancel);box.Children.Add(buttons);dlg.Content=box;
        if(example){dlg.Content=null;Content=new Border{Padding=new Thickness(46,0,46,0),Background=Background,Child=box};return false;}
        return dlg.ShowDialog()==true;
    }
}
