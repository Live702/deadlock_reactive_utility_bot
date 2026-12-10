
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096370 <.text+0x95370>:
   180096370:	4c 8b dc             	mov    r11,rsp
   180096373:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   18009637a:	33 c0                	xor    eax,eax
   18009637c:	48 8d 15 6d c6 aa 02 	lea    rdx,[rip+0x2aac66d]        # 0x182b429f0
   180096383:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096387:	48 8d 0d 2a c4 bc 03 	lea    rcx,[rip+0x3bcc42a]        # 0x183c627b8
   18009638e:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   180096393:	0f 57 c0             	xorps  xmm0,xmm0
   180096396:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   18009639a:	0f 57 c9             	xorps  xmm1,xmm1
   18009639d:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   1800963a2:	41 b9 00 20 08 00    	mov    r9d,0x82000
   1800963a8:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   1800963ad:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   1800963b2:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   1800963b6:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   1800963ba:	0f 57 d2             	xorps  xmm2,xmm2
   1800963bd:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   1800963c1:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   1800963c5:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   1800963c9:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   1800963cd:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   1800963d1:	b8 09 00 00 00       	mov    eax,0x9
   1800963d6:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   1800963db:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   1800963e0:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   1800963e5:	48 8d 05 e4 c5 aa 02 	lea    rax,[rip+0x2aac5e4]        # 0x182b429d0
   1800963ec:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1800963f1:	e8 da 50 1b 00       	call   0x18024b4d0
   1800963f6:	48 8d 0d 23 e9 89 02 	lea    rcx,[rip+0x289e923]        # 0x182934d20
   1800963fd:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   180096404:	e9 af 72 83 02       	jmp    0x1828cd6b8
