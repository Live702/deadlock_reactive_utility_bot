
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808411d0 <.text+0x8401d0>:
   1808411d0:	40 53                	rex push rbx
   1808411d2:	48 83 ec 20          	sub    rsp,0x20
   1808411d6:	48 8d 99 08 0e 00 00 	lea    rbx,[rcx+0xe08]
   1808411dd:	45 33 c0             	xor    r8d,r8d
   1808411e0:	48 8b cb             	mov    rcx,rbx
   1808411e3:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   1808411e8:	e8 83 1e eb ff       	call   0x1806f3070
   1808411ed:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   1808411f2:	48 8b cb             	mov    rcx,rbx
   1808411f5:	e8 e6 1e eb ff       	call   0x1806f30e0
   1808411fa:	48 8b 44 24 30       	mov    rax,QWORD PTR [rsp+0x30]
   1808411ff:	48 3b 05 5a 87 45 03 	cmp    rax,QWORD PTR [rip+0x345875a]        # 0x183c99960
   180841206:	74 5e                	je     0x180841266
   180841208:	48 3b 05 f1 86 45 03 	cmp    rax,QWORD PTR [rip+0x34586f1]        # 0x183c99900
   18084120f:	74 55                	je     0x180841266
   180841211:	48 3b 05 f0 86 45 03 	cmp    rax,QWORD PTR [rip+0x34586f0]        # 0x183c99908
   180841218:	74 4c                	je     0x180841266
   18084121a:	48 3b 05 ef 86 45 03 	cmp    rax,QWORD PTR [rip+0x34586ef]        # 0x183c99910
   180841221:	74 43                	je     0x180841266
   180841223:	48 3b 05 c6 5b 42 03 	cmp    rax,QWORD PTR [rip+0x3425bc6]        # 0x183c66df0
   18084122a:	74 3a                	je     0x180841266
   18084122c:	48 3b 05 ed 86 45 03 	cmp    rax,QWORD PTR [rip+0x34586ed]        # 0x183c99920
   180841233:	74 31                	je     0x180841266
   180841235:	48 3b 05 f4 86 45 03 	cmp    rax,QWORD PTR [rip+0x34586f4]        # 0x183c99930
   18084123c:	74 28                	je     0x180841266
   18084123e:	48 3b 05 f3 86 45 03 	cmp    rax,QWORD PTR [rip+0x34586f3]        # 0x183c99938
   180841245:	74 1f                	je     0x180841266
   180841247:	48 3b 05 ca 86 45 03 	cmp    rax,QWORD PTR [rip+0x34586ca]        # 0x183c99918
   18084124e:	74 16                	je     0x180841266
   180841250:	48 8b 05 b1 91 45 03 	mov    rax,QWORD PTR [rip+0x34591b1]        # 0x183c9a408
   180841257:	48 39 44 24 38       	cmp    QWORD PTR [rsp+0x38],rax
   18084125c:	74 08                	je     0x180841266
   18084125e:	32 c0                	xor    al,al
   180841260:	48 83 c4 20          	add    rsp,0x20
   180841264:	5b                   	pop    rbx
   180841265:	c3                   	ret
   180841266:	b0 01                	mov    al,0x1
   180841268:	48 83 c4 20          	add    rsp,0x20
   18084126c:	5b                   	pop    rbx
   18084126d:	c3                   	ret
