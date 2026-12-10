
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096960 <.text+0x95960>:
   180096960:	4c 8b dc             	mov    r11,rsp
   180096963:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   18009696a:	f3 0f 10 15 9a 14 a8 	movss  xmm2,DWORD PTR [rip+0x2a8149a]        # 0x182b17e0c
   180096971:	02 
   180096972:	48 8d 15 9f c2 aa 02 	lea    rdx,[rip+0x2aac29f]        # 0x182b42c18
   180096979:	33 c0                	xor    eax,eax
   18009697b:	48 8d 0d a6 be bc 03 	lea    rcx,[rip+0x3bcbea6]        # 0x183c62828
   180096982:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096986:	0f 57 c0             	xorps  xmm0,xmm0
   180096989:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   18009698e:	0f 57 c9             	xorps  xmm1,xmm1
   180096991:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   180096995:	41 b9 00 20 08 00    	mov    r9d,0x82000
   18009699b:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   1800969a0:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   1800969a5:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   1800969aa:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   1800969ae:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   1800969b2:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   1800969b6:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   1800969ba:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   1800969be:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   1800969c2:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   1800969c6:	b8 09 00 00 00       	mov    eax,0x9
   1800969cb:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   1800969d0:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   1800969d5:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   1800969da:	48 8d 05 c5 a5 92 02 	lea    rax,[rip+0x292a5c5]        # 0x1829c0fa6
   1800969e1:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   1800969e6:	e8 e5 4a 1b 00       	call   0x18024b4d0
   1800969eb:	48 8d 0d 4e e4 89 02 	lea    rcx,[rip+0x289e44e]        # 0x182934e40
   1800969f2:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   1800969f9:	e9 ba 6c 83 02       	jmp    0x1828cd6b8
