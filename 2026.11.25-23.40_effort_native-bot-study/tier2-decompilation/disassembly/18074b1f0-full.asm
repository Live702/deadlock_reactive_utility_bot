
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018074b1f0 <.text+0x74a1f0>:
   18074b1f0:	89 54 24 10          	mov    DWORD PTR [rsp+0x10],edx
   18074b1f4:	53                   	push   rbx
   18074b1f5:	48 83 ec 20          	sub    rsp,0x20
   18074b1f9:	48 8b d9             	mov    rbx,rcx
   18074b1fc:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   18074b201:	48 83 c1 08          	add    rcx,0x8
   18074b205:	4c 8b c1             	mov    r8,rcx
   18074b208:	e8 13 45 fe ff       	call   0x18072f720
   18074b20d:	83 f8 ff             	cmp    eax,0xffffffff
   18074b210:	75 0a                	jne    0x18074b21c
   18074b212:	33 c9                	xor    ecx,ecx
   18074b214:	8b c1                	mov    eax,ecx
   18074b216:	48 83 c4 20          	add    rsp,0x20
   18074b21a:	5b                   	pop    rbx
   18074b21b:	c3                   	ret
   18074b21c:	f7 43 14 ff ff ff 7f 	test   DWORD PTR [rbx+0x14],0x7fffffff
   18074b223:	75 13                	jne    0x18074b238
   18074b225:	33 c9                	xor    ecx,ecx
   18074b227:	48 98                	cdqe
   18074b229:	48 c1 e0 05          	shl    rax,0x5
   18074b22d:	48 8b 44 08 18       	mov    rax,QWORD PTR [rax+rcx*1+0x18]
   18074b232:	48 83 c4 20          	add    rsp,0x20
   18074b236:	5b                   	pop    rbx
   18074b237:	c3                   	ret
   18074b238:	48 8b 4b 18          	mov    rcx,QWORD PTR [rbx+0x18]
   18074b23c:	48 98                	cdqe
   18074b23e:	48 c1 e0 05          	shl    rax,0x5
   18074b242:	48 8b 44 08 18       	mov    rax,QWORD PTR [rax+rcx*1+0x18]
   18074b247:	48 83 c4 20          	add    rsp,0x20
   18074b24b:	5b                   	pop    rbx
   18074b24c:	c3                   	ret
