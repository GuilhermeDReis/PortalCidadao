IF EXIST "%userprofile%\Desktop\LIBERACAO_PORTAL\" (
	rd /s /q "%userprofile%\Desktop\LIBERACAO_PORTAL\"
) 
md "%userprofile%\Desktop\LIBERACAO_PORTAL\"

copy /Y "%CD%\release_tmp\bin\*.compiled" "%userprofile%\Desktop\LIBERACAO_PORTAL\"
copy /Y "%CD%\release_tmp\bin\App_Web_*.dll" "%userprofile%\Desktop\LIBERACAO_PORTAL\"
copy /Y "%CD%\release_tmp\bin\CodigoDeBarras.dll" "%userprofile%\Desktop\LIBERACAO_PORTAL\"
copy /Y "%CD%\release_tmp\bin\FEESC.*.dll" "%userprofile%\Desktop\LIBERACAO_PORTAL\"

timeout /t -1