
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180094f80 <.text+0x93f80>:
   180094f80:	48 89 6c 24 18       	mov    QWORD PTR [rsp+0x18],rbp
   180094f85:	57                   	push   rdi
   180094f86:	48 83 ec 40          	sub    rsp,0x40
   180094f8a:	e8 71 fe 65 00       	call   0x1806f4e00
   180094f8f:	48 8b f8             	mov    rdi,rax
   180094f92:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
   180094f99:	00 
   180094f9a:	48 8d 05 df be aa 02 	lea    rax,[rip+0x2aabedf]        # 0x182b40e80
   180094fa1:	48 89 44 24 20       	mov    QWORD PTR [rsp+0x20],rax
   180094fa6:	48 8d 05 8b ba bc 03 	lea    rax,[rip+0x3bcba8b]        # 0x183c60a38
   180094fad:	48 89 44 24 28       	mov    QWORD PTR [rsp+0x28],rax
   180094fb2:	48 63 2f             	movsxd rbp,DWORD PTR [rdi]
   180094fb5:	3b 6f 10             	cmp    ebp,DWORD PTR [rdi+0x10]
   180094fb8:	0f 85 be 00 00 00    	jne    0x18009507c
   180094fbe:	f7 47 14 00 00 00 40 	test   DWORD PTR [rdi+0x14],0x40000000
   180094fc5:	0f 85 b1 00 00 00    	jne    0x18009507c
   180094fcb:	8b 4f 10             	mov    ecx,DWORD PTR [rdi+0x10]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180094fce <.text+0x93fce>:
   180094fce:	48 89 5c 24 50       	mov    QWORD PTR [rsp+0x50],rbx

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180094fd3 <.text+0x93fd3>:
   180094fd3:	48 89 74 24 58       	mov    QWORD PTR [rsp+0x58],rsi
   180094fd8:	81 f9 fe ff ff 7f    	cmp    ecx,0x7ffffffe
   180094fde:	7e 0b                	jle    0x180094feb
   180094fe0:	ba 01 00 00 00       	mov    edx,0x1
   180094fe5:	ff 15 45 e3 90 02    	call   QWORD PTR [rip+0x290e345]        # 0x1829a3330
   180094feb:	8b 4f 10             	mov    ecx,DWORD PTR [rdi+0x10]
   180094fee:	41 b9 18 00 00 00    	mov    r9d,0x18
   180094ff4:	8b 57 14             	mov    edx,DWORD PTR [rdi+0x14]
   180094ff7:	81 e2 ff ff ff 3f    	and    edx,0x3fffffff
   180094ffd:	8d 71 01             	lea    esi,[rcx+0x1]
   180095000:	44 8b c6             	mov    r8d,esi
   180095003:	ff 15 37 e3 90 02    	call   QWORD PTR [rip+0x290e337]        # 0x1829a3340
   180095009:	8b d8                	mov    ebx,eax
   18009500b:	3b c6                	cmp    eax,esi
   18009500d:	7d 1f                	jge    0x18009502e
   18009500f:	85 c0                	test   eax,eax
   180095011:	75 0d                	jne    0x180095020
   180095013:	83 fe ff             	cmp    esi,0xffffffff
   180095016:	7f 08                	jg     0x180095020
   180095018:	bb ff ff ff ff       	mov    ebx,0xffffffff
   18009501d:	eb 0f                	jmp    0x18009502e
   18009501f:	90                   	nop
   180095020:	8d 04 33             	lea    eax,[rbx+rsi*1]
   180095023:	99                   	cdq
   180095024:	2b c2                	sub    eax,edx
   180095026:	d1 f8                	sar    eax,1
   180095028:	8b d8                	mov    ebx,eax
   18009502a:	3b c6                	cmp    eax,esi
   18009502c:	7c f2                	jl     0x180095020
   18009502e:	48 63 47 10          	movsxd rax,DWORD PTR [rdi+0x10]
   180095032:	48 8b 4f 08          	mov    rcx,QWORD PTR [rdi+0x8]
   180095036:	4c 8d 0c 40          	lea    r9,[rax+rax*2]
   18009503a:	48 63 c3             	movsxd rax,ebx
   18009503d:	49 c1 e1 03          	shl    r9,0x3
   180095041:	f7 47 14 00 00 00 c0 	test   DWORD PTR [rdi+0x14],0xc0000000
   180095048:	4c 8d 04 40          	lea    r8,[rax+rax*2]
   18009504c:	0f 94 c2             	sete   dl
   18009504f:	49 c1 e0 03          	shl    r8,0x3
   180095053:	ff 15 df e2 90 02    	call   QWORD PTR [rip+0x290e2df]        # 0x1829a3338
   180095059:	48 8b 74 24 58       	mov    rsi,QWORD PTR [rsp+0x58]
   18009505e:	48 89 47 08          	mov    QWORD PTR [rdi+0x8],rax
   180095062:	8b 47 14             	mov    eax,DWORD PTR [rdi+0x14]
   180095065:	a9 00 00 00 c0       	test   eax,0xc0000000
   18009506a:	74 08                	je     0x180095074

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018009506c <.text+0x9406c>:
   18009506c:	25 ff ff ff 3f       	and    eax,0x3fffffff
   180095071:	89 47 14             	mov    DWORD PTR [rdi+0x14],eax
   180095074:	89 5f 10             	mov    DWORD PTR [rdi+0x10],ebx
   180095077:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018009507c <.text+0x9407c>:
   18009507c:	ff 07                	inc    DWORD PTR [rdi]
   18009507e:	48 8d 0c 6d 00 00 00 	lea    rcx,[rbp*2+0x0]
   180095085:	00 
   180095086:	48 8b 47 08          	mov    rax,QWORD PTR [rdi+0x8]
   18009508a:	48 03 cd             	add    rcx,rbp
   18009508d:	0f 10 44 24 20       	movups xmm0,XMMWORD PTR [rsp+0x20]
   180095092:	48 8b 6c 24 60       	mov    rbp,QWORD PTR [rsp+0x60]
   180095097:	f2 0f 10 4c 24 30    	movsd  xmm1,QWORD PTR [rsp+0x30]
   18009509d:	0f 11 04 c8          	movups XMMWORD PTR [rax+rcx*8],xmm0
   1800950a1:	f2 0f 11 4c c8 10    	movsd  QWORD PTR [rax+rcx*8+0x10],xmm1
   1800950a7:	48 83 c4 40          	add    rsp,0x40
   1800950ab:	5f                   	pop    rdi
   1800950ac:	c3                   	ret
