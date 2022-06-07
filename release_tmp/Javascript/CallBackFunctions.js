function ForcePostBack(formName){
    if (document.getElementById(formName)){
        document.getElementById(formName).submit()
    }else
        document.forms[0].submit();
}
