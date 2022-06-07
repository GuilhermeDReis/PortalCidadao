function SomenteNumeros(e) {
    if (ASPxClientUtils.GetKeyCode(e.htmlEvent) == 8 ||
        ASPxClientUtils.GetKeyCode(e.htmlEvent) == 0 ||
        ASPxClientUtils.GetKeyCode(e.htmlEvent) == 9 ||
        ASPxClientUtils.GetKeyCode(e.htmlEvent) == 13) {
        return true;
    }
    if (ASPxClientUtils.GetKeyCode(e.htmlEvent) < 48 || ASPxClientUtils.GetKeyCode(e.htmlEvent) > 57) {
        ASPxClientUtils.PreventEvent(e.htmlEvent);
    }
}