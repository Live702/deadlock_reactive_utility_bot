
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180804160 <.text+0x803160>:
   180804160:	40 53                	rex push rbx
   180804162:	48 83 ec 20          	sub    rsp,0x20
   180804166:	8b 51 48             	mov    edx,DWORD PTR [rcx+0x48]
   180804169:	48 8b d9             	mov    rbx,rcx
   18080416c:	83 fa ff             	cmp    edx,0xffffffff
   18080416f:	74 79                	je     0x1808041ea
   180804171:	4c 8b 05 d8 7d 1c 03 	mov    r8,QWORD PTR [rip+0x31c7dd8]        # 0x1839cbf50
   180804178:	4d 85 c0             	test   r8,r8
   18080417b:	74 6d                	je     0x1808041ea
   18080417d:	83 fa fe             	cmp    edx,0xfffffffe
   180804180:	74 30                	je     0x1808041b2
   180804182:	8b c2                	mov    eax,edx
   180804184:	25 ff 7f 00 00       	and    eax,0x7fff
   180804189:	8b c8                	mov    ecx,eax
   18080418b:	48 c1 e8 09          	shr    rax,0x9
   18080418f:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180804193:	4d 85 c9             	test   r9,r9
   180804196:	74 1a                	je     0x1808041b2
   180804198:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   18080419e:	48 6b c1 70          	imul   rax,rcx,0x70
   1808041a2:	49 03 c1             	add    rax,r9
   1808041a5:	74 0b                	je     0x1808041b2
   1808041a7:	33 c9                	xor    ecx,ecx
   1808041a9:	39 50 10             	cmp    DWORD PTR [rax+0x10],edx
   1808041ac:	48 0f 45 c1          	cmovne rax,rcx
   1808041b0:	eb 04                	jmp    0x1808041b6
   1808041b2:	33 c9                	xor    ecx,ecx
   1808041b4:	8b c1                	mov    eax,ecx
   1808041b6:	48 85 c0             	test   rax,rax
   1808041b9:	74 2f                	je     0x1808041ea
   1808041bb:	48 83 38 00          	cmp    QWORD PTR [rax],0x0
   1808041bf:	74 29                	je     0x1808041ea
   1808041c1:	48 8b 43 38          	mov    rax,QWORD PTR [rbx+0x38]
   1808041c5:	48 8d 4c 24 30       	lea    rcx,[rsp+0x30]
   1808041ca:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
   1808041ce:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1808041d1:	e8 4a a1 20 00       	call   0x180a0e320
   1808041d6:	48 8d 53 4c          	lea    rdx,[rbx+0x4c]
   1808041da:	48 8d 4c 24 30       	lea    rcx,[rsp+0x30]
   1808041df:	e8 8c de a4 ff       	call   0x180252070
   1808041e4:	48 83 c4 20          	add    rsp,0x20
   1808041e8:	5b                   	pop    rbx
   1808041e9:	c3                   	ret
   1808041ea:	f3 0f 10 05 1a 32 1d 	movss  xmm0,DWORD PTR [rip+0x21d321a]        # 0x1829d740c
   1808041f1:	02 
   1808041f2:	48 83 c4 20          	add    rsp,0x20
   1808041f6:	5b                   	pop    rbx
   1808041f7:	c3                   	ret
