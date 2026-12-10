
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001800964b0 <.text+0x954b0>:
   1800964b0:	4c 8b dc             	mov    r11,rsp
   1800964b3:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   1800964ba:	33 c0                	xor    eax,eax
   1800964bc:	48 8d 15 1d c6 aa 02 	lea    rdx,[rip+0x2aac61d]        # 0x182b42ae0
   1800964c3:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   1800964c7:	48 8d 0d 0a c3 bc 03 	lea    rcx,[rip+0x3bcc30a]        # 0x183c627d8
   1800964ce:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   1800964d3:	0f 57 c0             	xorps  xmm0,xmm0
   1800964d6:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   1800964da:	0f 57 c9             	xorps  xmm1,xmm1
   1800964dd:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   1800964e2:	41 b9 00 20 08 00    	mov    r9d,0x82000
   1800964e8:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   1800964ed:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   1800964f2:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   1800964f6:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   1800964fa:	0f 57 d2             	xorps  xmm2,xmm2
   1800964fd:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096501:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   180096505:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   180096509:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   18009650d:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096511:	b8 09 00 00 00       	mov    eax,0x9
   180096516:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   18009651b:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096520:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180096525:	48 8d 05 64 c5 aa 02 	lea    rax,[rip+0x2aac564]        # 0x182b42a90
   18009652c:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096531:	e8 9a 4f 1b 00       	call   0x18024b4d0
   180096536:	48 8d 0d 23 e8 89 02 	lea    rcx,[rip+0x289e823]        # 0x182934d60
   18009653d:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096544:	e9 6f 71 83 02       	jmp    0x1828cd6b8
