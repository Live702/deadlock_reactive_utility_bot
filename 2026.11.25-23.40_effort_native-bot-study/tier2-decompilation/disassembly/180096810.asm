
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180096810 <.text+0x95810>:
   180096810:	4c 8b dc             	mov    r11,rsp
   180096813:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
   18009681a:	f3 0f 10 15 22 0b 94 	movss  xmm2,DWORD PTR [rip+0x2940b22]        # 0x1829d7344
   180096821:	02 
   180096822:	48 8d 15 77 c3 aa 02 	lea    rdx,[rip+0x2aac377]        # 0x182b42ba0
   180096829:	33 c0                	xor    eax,eax
   18009682b:	48 8d 0d c6 bf bc 03 	lea    rcx,[rip+0x3bcbfc6]        # 0x183c627f8
   180096832:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180096836:	0f 57 c0             	xorps  xmm0,xmm0
   180096839:	66 89 44 24 34       	mov    WORD PTR [rsp+0x34],ax
   18009683e:	0f 57 c9             	xorps  xmm1,xmm1
   180096841:	88 44 24 36          	mov    BYTE PTR [rsp+0x36],al
   180096845:	41 b9 00 20 08 00    	mov    r9d,0x82000
   18009684b:	0f 11 44 24 37       	movups XMMWORD PTR [rsp+0x37],xmm0
   180096850:	0f 11 4c 24 47       	movups XMMWORD PTR [rsp+0x47],xmm1
   180096855:	0f 11 44 24 57       	movups XMMWORD PTR [rsp+0x57],xmm0
   18009685a:	49 89 43 b0          	mov    QWORD PTR [r11-0x50],rax
   18009685e:	49 89 43 b8          	mov    QWORD PTR [r11-0x48],rax
   180096862:	49 89 43 c0          	mov    QWORD PTR [r11-0x40],rax
   180096866:	49 89 43 c8          	mov    QWORD PTR [r11-0x38],rax
   18009686a:	49 89 43 d0          	mov    QWORD PTR [r11-0x30],rax
   18009686e:	41 88 43 e8          	mov    BYTE PTR [r11-0x18],al
   180096872:	49 89 43 e0          	mov    QWORD PTR [r11-0x20],rax
   180096876:	b8 09 00 00 00       	mov    eax,0x9
   18009687b:	66 41 89 43 d8       	mov    WORD PTR [r11-0x28],ax
   180096880:	48 8d 44 24 30       	lea    rax,[rsp+0x30]
   180096885:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   18009688a:	48 8d 05 df c2 aa 02 	lea    rax,[rip+0x2aac2df]        # 0x182b42b70
   180096891:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180096896:	e8 35 4c 1b 00       	call   0x18024b4d0
   18009689b:	48 8d 0d 5e e5 89 02 	lea    rcx,[rip+0x289e55e]        # 0x182934e00
   1800968a2:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
   1800968a9:	e9 0a 6e 83 02       	jmp    0x1828cd6b8
