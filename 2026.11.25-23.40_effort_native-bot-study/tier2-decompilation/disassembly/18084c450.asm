
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084c450 <.text+0x84b450>:
   18084c450:	40 55                	rex push rbp
   18084c452:	57                   	push   rdi
   18084c453:	48 8d 6c 24 b1       	lea    rbp,[rsp-0x4f]
   18084c458:	48 81 ec e8 00 00 00 	sub    rsp,0xe8
   18084c45f:	80 b9 b8 17 00 00 00 	cmp    BYTE PTR [rcx+0x17b8],0x0
   18084c466:	48 8b f9             	mov    rdi,rcx
   18084c469:	0f 85 f4 07 00 00    	jne    0x18084cc63
   18084c46f:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   18084c473:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
