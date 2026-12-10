
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001800962d0 <.text+0x952d0>:
   1800962d0:	4c 8b dc             	mov    r11,rsp
   1800962d3:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   1800962da:	f3 0f 10 15 6e 10 94 	movss  xmm2,DWORD PTR [rip+0x294106e]        # 0x1829d7350
   1800962e1:	02 
   1800962e2:	48 8d 15 bf c6 aa 02 	lea    rdx,[rip+0x2aac6bf]        # 0x182b429a8
   1800962e9:	33 c0                	xor    eax,eax
   1800962eb:	48 8d 0d b6 c4 bc 03 	lea    rcx,[rip+0x3bcc4b6]        # 0x183c627a8
   1800962f2:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   1800962f6:	0f 57 c0             	xorps  xmm0,xmm0
   1800962f9:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   1800962fe:	0f 57 c9             	xorps  xmm1,xmm1
   180096301:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   180096305:	41 b9 00 20 08 00    	mov    r9d,0x82000
   18009630b:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096310:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096315:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   18009631a:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   18009631e:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096322:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096326:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   18009632a:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   18009632e:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096332:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096336:	b8 09 00 00 00       	mov    eax,0x9
   18009633b:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   180096340:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096345:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   18009634a:	48 8d 05 0f c6 aa 02 	lea    rax,[rip+0x2aac60f]        # 0x182b42960
   180096351:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096356:	e8 75 51 1b 00       	call   0x18024b4d0
   18009635b:	48 8d 0d 9e e9 89 02 	lea    rcx,[rip+0x289e99e]        # 0x182934d00
   180096362:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096369:	e9 4a 73 83 02       	jmp    0x1828cd6b8
