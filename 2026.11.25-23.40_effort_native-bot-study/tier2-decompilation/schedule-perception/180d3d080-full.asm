
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d080 <.text+0xd3c080>:
   180d3d080:	4c 8d 05 39 b2 ff ff 	lea    r8,[rip+0xffffffffffffb239]        # 0x180d382c0
   180d3d087:	33 d2                	xor    edx,edx
   180d3d089:	48 8d 0d 60 36 04 03 	lea    rcx,[rip+0x3043660]        # 0x183d806f0
   180d3d090:	e9 ab ca 9a ff       	jmp    0x1806e9b40
   180d3d095:	cc                   	int3
   180d3d096:	cc                   	int3
   180d3d097:	cc                   	int3
   180d3d098:	cc                   	int3
   180d3d099:	cc                   	int3
   180d3d09a:	cc                   	int3
   180d3d09b:	cc                   	int3
   180d3d09c:	cc                   	int3
   180d3d09d:	cc                   	int3
   180d3d09e:	cc                   	int3
   180d3d09f:	cc                   	int3
   180d3d0a0:	0f b6 05 59 36 04 03 	movzx  eax,BYTE PTR [rip+0x3043659]        # 0x183d80700
   180d3d0a7:	c3                   	ret
   180d3d0a8:	cc                   	int3
   180d3d0a9:	cc                   	int3
   180d3d0aa:	cc                   	int3
   180d3d0ab:	cc                   	int3
   180d3d0ac:	cc                   	int3
   180d3d0ad:	cc                   	int3
   180d3d0ae:	cc                   	int3
   180d3d0af:	cc                   	int3
   180d3d0b0:	40 55                	rex push rbp
   180d3d0b2:	41 56                	push   r14
   180d3d0b4:	41 57                	push   r15
   180d3d0b6:	48 8d 6c 24 b9       	lea    rbp,[rsp-0x47]
   180d3d0bb:	48 81 ec 00 01 00 00 	sub    rsp,0x100
   180d3d0c2:	4c 8b f1             	mov    r14,rcx
   180d3d0c5:	e8 f6 07 9b ff       	call   0x1806ed8c0
   180d3d0ca:	4c 8b f8             	mov    r15,rax
   180d3d0cd:	48 85 c0             	test   rax,rax
   180d3d0d0:	0f 84 ef 04 00 00    	je     0x180d3d5c5
   180d3d0d6:	0f b6 80 f1 02 00 00 	movzx  eax,BYTE PTR [rax+0x2f1]
   180d3d0dd:	fe c8                	dec    al
   180d3d0df:	3c 01                	cmp    al,0x1
   180d3d0e1:	0f                   	.byte 0xf
   180d3d0e2:	87 de                	xchg   esi,ebx
