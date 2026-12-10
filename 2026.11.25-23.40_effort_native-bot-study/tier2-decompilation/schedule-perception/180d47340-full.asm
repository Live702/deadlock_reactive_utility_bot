
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d47340 <.text+0xd46340>:
   180d47340:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   180d47345:	57                   	push   rdi
   180d47346:	48 83 ec 20          	sub    rsp,0x20
   180d4734a:	8b 41 50             	mov    eax,DWORD PTR [rcx+0x50]
   180d4734d:	48 8d 59 58          	lea    rbx,[rcx+0x58]
   180d47351:	83 e8 01             	sub    eax,0x1

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d47354 <.text+0xd46354>:
   180d47354:	48 89 6c 24 30       	mov    QWORD PTR [rsp+0x30],rbp
   180d47359:	48 63 f8             	movsxd rdi,eax
   180d4735c:	48 8b e9             	mov    rbp,rcx
   180d4735f:	78 2c                	js     0x180d4738d

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d47361 <.text+0xd46361>:
   180d47361:	48 89 74 24 38       	mov    QWORD PTR [rsp+0x38],rsi
   180d47366:	48 8d 34 7f          	lea    rsi,[rdi+rdi*2]
   180d4736a:	48 c1 e6 03          	shl    rsi,0x3
   180d4736e:	66 90                	xchg   ax,ax
   180d47370:	48 8b 0b             	mov    rcx,QWORD PTR [rbx]
   180d47373:	33 d2                	xor    edx,edx
   180d47375:	48 03 ce             	add    rcx,rsi
   180d47378:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d4737b:	ff 50 20             	call   QWORD PTR [rax+0x20]
   180d4737e:	48 83 c6 e8          	add    rsi,0xffffffffffffffe8
   180d47382:	48 83 ef 01          	sub    rdi,0x1
   180d47386:	79 e8                	jns    0x180d47370
   180d47388:	48 8b 74 24 38       	mov    rsi,QWORD PTR [rsp+0x38]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d4738d <.text+0xd4638d>:
   180d4738d:	33 ff                	xor    edi,edi
   180d4738f:	89 7d 50             	mov    DWORD PTR [rbp+0x50],edi
   180d47392:	f7 43 0c 00 00 00 c0 	test   DWORD PTR [rbx+0xc],0xc0000000
   180d47399:	48 8b 6c 24 30       	mov    rbp,QWORD PTR [rsp+0x30]
   180d4739e:	75 1e                	jne    0x180d473be

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d473a0 <.text+0xd463a0>:
   180d473a0:	48 8b 13             	mov    rdx,QWORD PTR [rbx]
   180d473a3:	48 85 d2             	test   rdx,rdx
   180d473a6:	74 13                	je     0x180d473bb
   180d473a8:	48 8b 05 69 c1 c5 01 	mov    rax,QWORD PTR [rip+0x1c5c169]        # 0x1829a3518
   180d473af:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d473b2:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d473b5:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180d473b8:	48 89 3b             	mov    QWORD PTR [rbx],rdi
   180d473bb:	89 7b 08             	mov    DWORD PTR [rbx+0x8],edi
   180d473be:	48 8b 5c 24 40       	mov    rbx,QWORD PTR [rsp+0x40]
   180d473c3:	48 83 c4 20          	add    rsp,0x20
   180d473c7:	5f                   	pop    rdi
   180d473c8:	c3                   	ret
