"""Transport completion only; no checker artifact is required for native-aim."""
def verdict(manifest):
    if manifest.get('outcome')!='exited':return 'STOP'
    code=manifest.get('serverExit')
    if type(code) is not int or code!=0:return 'STOP'
    if manifest.get('liveUnchanged') is not True:return 'STOP'
    if manifest.get('mode') in ('native-aim','leash-twelve'):
        if manifest.get('nativeAimRestoration',{}).get('restored') is not True:return 'STOP'
    return 'COMPLETE'
