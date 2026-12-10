
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805dfdd0 <.text+0x5dedd0>:
   1805dfdd0:	40 55                	rex push rbp
   1805dfdd2:	53                   	push   rbx
   1805dfdd3:	56                   	push   rsi
   1805dfdd4:	48 8d 6c 24 b9       	lea    rbp,[rsp-0x47]
   1805dfdd9:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
   1805dfde0:	45 33 c9             	xor    r9d,r9d
   1805dfde3:	4c 8d 45 0f          	lea    r8,[rbp+0xf]
   1805dfde7:	33 d2                	xor    edx,edx
   1805dfde9:	48 8d 4d f7          	lea    rcx,[rbp-0x9]
   1805dfded:	e8 3e 2a ee 01       	call   0x1824c2830
   1805dfdf2:	48 8d 35 77 68 52 02 	lea    rsi,[rip+0x2526877]        # 0x182b06670
   1805dfdf9:	48 8d 4d f7          	lea    rcx,[rbp-0x9]
   1805dfdfd:	48 89 75 0f          	mov    QWORD PTR [rbp+0xf],rsi
   1805dfe01:	e8 4a 13 ef 01       	call   0x1824d1150
   1805dfe06:	48 8b d8             	mov    rbx,rax
   1805dfe09:	48 85 c0             	test   rax,rax
   1805dfe0c:	0f 84 1e 01 00 00    	je     0x1805dff30

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805dfe12 <.text+0x5dee12>:
   1805dfe12:	48 89 bc 24 d0 00 00 	mov    QWORD PTR [rsp+0xd0],rdi
   1805dfe19:	00 
   1805dfe1a:	33 ff                	xor    edi,edi
   1805dfe1c:	4c 89 a4 24 d8 00 00 	mov    QWORD PTR [rsp+0xd8],r12
   1805dfe23:	00 
   1805dfe24:	4c 8d 25 a5 44 52 02 	lea    r12,[rip+0x25244a5]        # 0x182b042d0
   1805dfe2b:	4c 89 ac 24 e0 00 00 	mov    QWORD PTR [rsp+0xe0],r13
   1805dfe32:	00 
   1805dfe33:	4c 8d 2d 06 45 52 02 	lea    r13,[rip+0x2524506]        # 0x182b04340
   1805dfe3a:	4c 89 b4 24 a8 00 00 	mov    QWORD PTR [rsp+0xa8],r14
   1805dfe41:	00 
   1805dfe42:	4c 8d 35 87 26 52 02 	lea    r14,[rip+0x2522687]        # 0x182b024d0
   1805dfe49:	4c 89 bc 24 a0 00 00 	mov    QWORD PTR [rsp+0xa0],r15
   1805dfe50:	00 
   1805dfe51:	4c 8d 3d b8 36 52 02 	lea    r15,[rip+0x25236b8]        # 0x182b03510
   1805dfe58:	0f 1f 84 00 00 00 00 	nop    DWORD PTR [rax+rax*1+0x0]
   1805dfe5f:	00 
   1805dfe60:	48 c7 45 bf 00 04 00 	mov    QWORD PTR [rbp-0x41],0x400
   1805dfe67:	00 
   1805dfe68:	48 8d 8b 08 0e 00 00 	lea    rcx,[rbx+0xe08]
   1805dfe6f:	4c 89 75 b7          	mov    QWORD PTR [rbp-0x49],r14
   1805dfe73:	4c 8d 45 d7          	lea    r8,[rbp-0x29]
   1805dfe77:	0f 10 45 b7          	movups xmm0,XMMWORD PTR [rbp-0x49]
   1805dfe7b:	4c 89 7d c7          	mov    QWORD PTR [rbp-0x39],r15
   1805dfe7f:	48 8d 15 9a 44 52 02 	lea    rdx,[rip+0x252449a]        # 0x182b04320
   1805dfe86:	f2 0f 10 4d c7       	movsd  xmm1,QWORD PTR [rbp-0x39]
   1805dfe8b:	0f 29 45 d7          	movaps XMMWORD PTR [rbp-0x29],xmm0
   1805dfe8f:	f2 0f 11 4d e7       	movsd  QWORD PTR [rbp-0x19],xmm1
   1805dfe94:	e8 17 8f 10 00       	call   0x1806e8db0
   1805dfe99:	48 8b 83 d0 0e 00 00 	mov    rax,QWORD PTR [rbx+0xed0]
   1805dfea0:	4c 8d 4d d7          	lea    r9,[rbp-0x29]
   1805dfea4:	48 85 c0             	test   rax,rax
   1805dfea7:	48 c7 45 bf a1 01 00 	mov    QWORD PTR [rbp-0x41],0x1a1
   1805dfeae:	00 
   1805dfeaf:	4c 89 65 b7          	mov    QWORD PTR [rbp-0x49],r12
   1805dfeb3:	0f 10 45 b7          	movups xmm0,XMMWORD PTR [rbp-0x49]
   1805dfeb7:	48 8d 48 48          	lea    rcx,[rax+0x48]
   1805dfebb:	4c 89 6d c7          	mov    QWORD PTR [rbp-0x39],r13
   1805dfebf:	f2 0f 10 4d c7       	movsd  xmm1,QWORD PTR [rbp-0x39]
   1805dfec4:	48 0f 44 cf          	cmove  rcx,rdi
   1805dfec8:	45 33 c0             	xor    r8d,r8d
   1805dfecb:	0f 29 45 d7          	movaps XMMWORD PTR [rbp-0x29],xmm0
   1805dfecf:	33 d2                	xor    edx,edx
   1805dfed1:	f2 0f 11 4d e7       	movsd  QWORD PTR [rbp-0x19],xmm1
   1805dfed6:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1805dfed9:	ff 50 68             	call   QWORD PTR [rax+0x68]
   1805dfedc:	45 33 c9             	xor    r9d,r9d
   1805dfedf:	4c 8d 45 2f          	lea    r8,[rbp+0x2f]
   1805dfee3:	48 8b d3             	mov    rdx,rbx
   1805dfee6:	48 8d 4d 17          	lea    rcx,[rbp+0x17]
   1805dfeea:	e8 41 29 ee 01       	call   0x1824c2830
   1805dfeef:	48 8d 4d 17          	lea    rcx,[rbp+0x17]
   1805dfef3:	48 89 75 2f          	mov    QWORD PTR [rbp+0x2f],rsi
   1805dfef7:	e8 54 12 ef 01       	call   0x1824d1150
   1805dfefc:	48 8b d8             	mov    rbx,rax
   1805dfeff:	48 85 c0             	test   rax,rax
   1805dff02:	0f 85 58 ff ff ff    	jne    0x1805dfe60
   1805dff08:	4c 8b bc 24 a0 00 00 	mov    r15,QWORD PTR [rsp+0xa0]
   1805dff0f:	00 
   1805dff10:	4c 8b b4 24 a8 00 00 	mov    r14,QWORD PTR [rsp+0xa8]
   1805dff17:	00 
   1805dff18:	4c 8b ac 24 e0 00 00 	mov    r13,QWORD PTR [rsp+0xe0]
   1805dff1f:	00 
   1805dff20:	4c 8b a4 24 d8 00 00 	mov    r12,QWORD PTR [rsp+0xd8]
   1805dff27:	00 
   1805dff28:	48 8b bc 24 d0 00 00 	mov    rdi,QWORD PTR [rsp+0xd0]
   1805dff2f:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805dff30 <.text+0x5def30>:
   1805dff30:	48 8d 0d f9 a1 11 03 	lea    rcx,[rip+0x311a1f9]        # 0x1836fa130
   1805dff37:	48 81 c4 b0 00 00 00 	add    rsp,0xb0
   1805dff3e:	5e                   	pop    rsi
   1805dff3f:	5b                   	pop    rbx
   1805dff40:	5d                   	pop    rbp
   1805dff41:	e9 0a 32 11 00       	jmp    0x1806f3150
