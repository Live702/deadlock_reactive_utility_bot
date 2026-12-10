
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180752fd0 <.text+0x751fd0>:
   180752fd0:	48 89 5c 24 20       	mov    QWORD PTR [rsp+0x20],rbx
   180752fd5:	55                   	push   rbp
   180752fd6:	56                   	push   rsi
   180752fd7:	57                   	push   rdi
   180752fd8:	48 8b ec             	mov    rbp,rsp
   180752fdb:	48 83 ec 50          	sub    rsp,0x50
   180752fdf:	48 8d 05 ba 65 15 03 	lea    rax,[rip+0x31565ba]        # 0x1838a95a0

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180752fe6 <.text+0x751fe6>:
   180752fe6:	4c 89 74 24 70       	mov    QWORD PTR [rsp+0x70],r14
   180752feb:	49 8b f8             	mov    rdi,r8
   180752fee:	48 8b da             	mov    rbx,rdx
   180752ff1:	48 8b f1             	mov    rsi,rcx
   180752ff4:	4c 3b c0             	cmp    r8,rax
   180752ff7:	75 39                	jne    0x180753032
   180752ff9:	48 83 ba 40 01 00 00 	cmp    QWORD PTR [rdx+0x140],0x0
   180753000:	00 
   180753001:	75 2f                	jne    0x180753032
   180753003:	44 8b 05 f6 8b e5 03 	mov    r8d,DWORD PTR [rip+0x3e58bf6]        # 0x1845abc00
   18075300a:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   180753011:	00 00 
   180753013:	b9 48 4b 00 00       	mov    ecx,0x4b48
   180753018:	4a 8b 04 c0          	mov    rax,QWORD PTR [rax+r8*8]
   18075301c:	8b 04 01             	mov    eax,DWORD PTR [rcx+rax*1]
   18075301f:	39 05 5b 61 50 03    	cmp    DWORD PTR [rip+0x350615b],eax        # 0x183c59180
   180753025:	0f 8f e4 14 00 00    	jg     0x18075450f
   18075302b:	48 8b 3d 46 61 50 03 	mov    rdi,QWORD PTR [rip+0x3506146]        # 0x183c59178
   180753032:	45 33 f6             	xor    r14d,r14d
   180753035:	44 89 75 28          	mov    DWORD PTR [rbp+0x28],r14d
   180753039:	4c 39 b3 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],r14
   180753040:	74 12                	je     0x180753054
   180753042:	33 d2                	xor    edx,edx
   180753044:	48 8b cb             	mov    rcx,rbx
   180753047:	e8 54 aa 15 02       	call   0x1828adaa0
   18075304c:	84 c0                	test   al,al
   18075304e:	0f 84 08 01 00 00    	je     0x18075315c
   180753054:	48 8b 83 28 01 00 00 	mov    rax,QWORD PTR [rbx+0x128]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018075305b <.text+0x75205b>:
   18075305b:	4c 89 bc 24 80 00 00 	mov    QWORD PTR [rsp+0x80],r15
   180753062:	00 
   180753063:	4c 8d 3d de 94 3d 02 	lea    r15,[rip+0x23d94de]        # 0x182b2c548
   18075306a:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18075306d:	c0 e9 02             	shr    cl,0x2
   180753070:	80 e1 0f             	and    cl,0xf
   180753073:	80 f9 01             	cmp    cl,0x1
   180753076:	74 4b                	je     0x1807530c3
   180753078:	80 f9 09             	cmp    cl,0x9
   18075307b:	74 19                	je     0x180753096
   18075307d:	e8 ee e5 14 02       	call   0x1828a1670
   180753082:	4c 8b c0             	mov    r8,rax
   180753085:	48 8d 15 04 5d 27 02 	lea    rdx,[rip+0x2275d04]        # 0x1829c8d90
   18075308c:	48 8b cb             	mov    rcx,rbx
   18075308f:	e8 dc ea b5 ff       	call   0x1802b1b70
   180753094:	eb 2d                	jmp    0x1807530c3
   180753096:	45 33 c9             	xor    r9d,r9d
   180753099:	c7 45 e0 60 26 43 0b 	mov    DWORD PTR [rbp-0x20],0xb432660
   1807530a0:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807530a4:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807530ab:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807530af:	4c 89 7d e8          	mov    QWORD PTR [rbp-0x18],r15
   1807530b3:	48 8b c8             	mov    rcx,rax
   1807530b6:	e8 e5 ca 14 02       	call   0x18289fba0
   1807530bb:	4c 8b f0             	mov    r14,rax
   1807530be:	48 85 c0             	test   rax,rax
   1807530c1:	75 5a                	jne    0x18075311d
   1807530c3:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807530ca:	00 
   1807530cb:	0f 85 83 00 00 00    	jne    0x180753154
   1807530d1:	45 33 c0             	xor    r8d,r8d
   1807530d4:	c7 45 f0 60 26 43 0b 	mov    DWORD PTR [rbp-0x10],0xb432660
   1807530db:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807530df:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   1807530e6:	48 8b cf             	mov    rcx,rdi
   1807530e9:	4c 89 7d f8          	mov    QWORD PTR [rbp-0x8],r15
   1807530ed:	e8 ae 9e 15 02       	call   0x1828acfa0
   1807530f2:	45 33 c9             	xor    r9d,r9d
   1807530f5:	4c 8b c6             	mov    r8,rsi
   1807530f8:	48 8b cb             	mov    rcx,rbx
   1807530fb:	48 85 c0             	test   rax,rax
   1807530fe:	75 0e                	jne    0x18075310e
   180753100:	48 8d 15 b9 7a e5 03 	lea    rdx,[rip+0x3e57ab9]        # 0x1845aabc0
   180753107:	e8 d4 d9 fd ff       	call   0x180730ae0
   18075310c:	eb 46                	jmp    0x180753154
   18075310e:	48 8b d0             	mov    rdx,rax
   180753111:	e8 ca d9 fd ff       	call   0x180730ae0
   180753116:	4d 85 f6             	test   r14,r14
   180753119:	74 39                	je     0x180753154
   18075311b:	eb 2f                	jmp    0x18075314c
   18075311d:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753121:	c7 45 f0 60 26 43 0b 	mov    DWORD PTR [rbp-0x10],0xb432660
   180753128:	48 8b cb             	mov    rcx,rbx
   18075312b:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753132:	4c 89 7d f8          	mov    QWORD PTR [rbp-0x8],r15
   180753136:	e8 f5 a6 15 02       	call   0x1828ad830
   18075313b:	45 33 c9             	xor    r9d,r9d
   18075313e:	4c 8b c6             	mov    r8,rsi
   180753141:	49 8b d6             	mov    rdx,r14
   180753144:	48 8b cb             	mov    rcx,rbx
   180753147:	e8 94 d9 fd ff       	call   0x180730ae0
   18075314c:	48 8b cb             	mov    rcx,rbx
   18075314f:	e8 1c a5 15 02       	call   0x1828ad670
   180753154:	4c 8b bc 24 80 00 00 	mov    r15,QWORD PTR [rsp+0x80]
   18075315b:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018075315c <.text+0x75215c>:
   18075315c:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753163:	00 
   180753164:	4c 8b 74 24 70       	mov    r14,QWORD PTR [rsp+0x70]
   180753169:	74 0e                	je     0x180753179

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018075316b <.text+0x75216b>:
   18075316b:	33 d2                	xor    edx,edx
   18075316d:	48 8b cb             	mov    rcx,rbx
   180753170:	e8 2b a9 15 02       	call   0x1828adaa0
   180753175:	84 c0                	test   al,al
   180753177:	74 32                	je     0x1807531ab
   180753179:	48 8d 05 d8 93 3d 02 	lea    rax,[rip+0x23d93d8]        # 0x182b2c558
   180753180:	c7 45 f0 76 f9 df 50 	mov    DWORD PTR [rbp-0x10],0x50dff976
   180753187:	4c 8d 4e 04          	lea    r9,[rsi+0x4]
   18075318b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075318f:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753193:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   18075319a:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075319e:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807531a3:	48 8b cb             	mov    rcx,rbx
   1807531a6:	e8 15 26 af ff       	call   0x1802457c0
   1807531ab:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807531b2:	00 
   1807531b3:	74 0e                	je     0x1807531c3
   1807531b5:	33 d2                	xor    edx,edx
   1807531b7:	48 8b cb             	mov    rcx,rbx
   1807531ba:	e8 e1 a8 15 02       	call   0x1828adaa0
   1807531bf:	84 c0                	test   al,al
   1807531c1:	74 32                	je     0x1807531f5
   1807531c3:	48 8d 05 a6 93 3d 02 	lea    rax,[rip+0x23d93a6]        # 0x182b2c570
   1807531ca:	c7 45 f0 f4 a9 36 01 	mov    DWORD PTR [rbp-0x10],0x136a9f4
   1807531d1:	4c 8d 4e 08          	lea    r9,[rsi+0x8]
   1807531d5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807531d9:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807531dd:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   1807531e4:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807531e8:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807531ed:	48 8b cb             	mov    rcx,rbx
   1807531f0:	e8 cb 25 af ff       	call   0x1802457c0
   1807531f5:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807531fc:	00 
   1807531fd:	74 0e                	je     0x18075320d
   1807531ff:	33 d2                	xor    edx,edx
   180753201:	48 8b cb             	mov    rcx,rbx
   180753204:	e8 97 a8 15 02       	call   0x1828adaa0
   180753209:	84 c0                	test   al,al
   18075320b:	74 2c                	je     0x180753239
   18075320d:	48 8d 05 7c 93 3d 02 	lea    rax,[rip+0x23d937c]        # 0x182b2c590
   180753214:	48 c7 45 f0 00 45 7d 	mov    QWORD PTR [rbp-0x10],0xffffffffaf7d4500
   18075321b:	af 
   18075321c:	4c 8d 4e 0c          	lea    r9,[rsi+0xc]
   180753220:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753224:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753228:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   18075322d:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753231:	48 8b cb             	mov    rcx,rbx
   180753234:	e8 87 25 af ff       	call   0x1802457c0
   180753239:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753240:	00 
   180753241:	74 0e                	je     0x180753251
   180753243:	33 d2                	xor    edx,edx
   180753245:	48 8b cb             	mov    rcx,rbx
   180753248:	e8 53 a8 15 02       	call   0x1828adaa0
   18075324d:	84 c0                	test   al,al
   18075324f:	74 2c                	je     0x18075327d
   180753251:	48 8d 05 58 93 3d 02 	lea    rax,[rip+0x23d9358]        # 0x182b2c5b0
   180753258:	48 c7 45 f0 6e 84 40 	mov    QWORD PTR [rbp-0x10],0xffffffffeb40846e
   18075325f:	eb 
   180753260:	4c 8d 4e 10          	lea    r9,[rsi+0x10]
   180753264:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753268:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   18075326c:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753271:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753275:	48 8b cb             	mov    rcx,rbx
   180753278:	e8 a3 34 af ff       	call   0x180246720
   18075327d:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753284:	00 
   180753285:	74 0e                	je     0x180753295
   180753287:	33 d2                	xor    edx,edx
   180753289:	48 8b cb             	mov    rcx,rbx
   18075328c:	e8 0f a8 15 02       	call   0x1828adaa0
   180753291:	84 c0                	test   al,al
   180753293:	74 32                	je     0x1807532c7
   180753295:	48 8d 05 34 93 3d 02 	lea    rax,[rip+0x23d9334]        # 0x182b2c5d0
   18075329c:	c7 45 f0 7a 01 1a 5f 	mov    DWORD PTR [rbp-0x10],0x5f1a017a
   1807532a3:	4c 8d 4e 14          	lea    r9,[rsi+0x14]
   1807532a7:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807532ab:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807532af:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   1807532b6:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807532ba:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807532bf:	48 8b cb             	mov    rcx,rbx
   1807532c2:	e8 f9 24 af ff       	call   0x1802457c0
   1807532c7:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807532ce:	00 
   1807532cf:	74 0e                	je     0x1807532df
   1807532d1:	33 d2                	xor    edx,edx
   1807532d3:	48 8b cb             	mov    rcx,rbx
   1807532d6:	e8 c5 a7 15 02       	call   0x1828adaa0
   1807532db:	84 c0                	test   al,al
   1807532dd:	74 32                	je     0x180753311
   1807532df:	48 8d 05 0a 93 3d 02 	lea    rax,[rip+0x23d930a]        # 0x182b2c5f0
   1807532e6:	c7 45 f0 22 5d 7b 27 	mov    DWORD PTR [rbp-0x10],0x277b5d22
   1807532ed:	4c 8d 4e 18          	lea    r9,[rsi+0x18]
   1807532f1:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807532f5:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807532f9:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753300:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753304:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753309:	48 8b cb             	mov    rcx,rbx
   18075330c:	e8 af 24 af ff       	call   0x1802457c0
   180753311:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753318:	00 
   180753319:	74 0e                	je     0x180753329
   18075331b:	33 d2                	xor    edx,edx
   18075331d:	48 8b cb             	mov    rcx,rbx
   180753320:	e8 7b a7 15 02       	call   0x1828adaa0
   180753325:	84 c0                	test   al,al
   180753327:	74 2c                	je     0x180753355
   180753329:	48 8d 05 e0 92 3d 02 	lea    rax,[rip+0x23d92e0]        # 0x182b2c610
   180753330:	48 c7 45 f0 b5 94 93 	mov    QWORD PTR [rbp-0x10],0xffffffffeb9394b5
   180753337:	eb 
   180753338:	4c 8d 4e 1c          	lea    r9,[rsi+0x1c]
   18075333c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753340:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753344:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753349:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075334d:	48 8b cb             	mov    rcx,rbx
   180753350:	e8 6b 24 af ff       	call   0x1802457c0
   180753355:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075335c:	00 
   18075335d:	74 0e                	je     0x18075336d
   18075335f:	33 d2                	xor    edx,edx
   180753361:	48 8b cb             	mov    rcx,rbx
   180753364:	e8 37 a7 15 02       	call   0x1828adaa0
   180753369:	84 c0                	test   al,al
   18075336b:	74 32                	je     0x18075339f
   18075336d:	48 8d 05 bc 92 3d 02 	lea    rax,[rip+0x23d92bc]        # 0x182b2c630
   180753374:	c7 45 f0 47 42 56 51 	mov    DWORD PTR [rbp-0x10],0x51564247
   18075337b:	4c 8d 4e 20          	lea    r9,[rsi+0x20]
   18075337f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753383:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753387:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   18075338e:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753392:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753397:	48 8b cb             	mov    rcx,rbx
   18075339a:	e8 21 24 af ff       	call   0x1802457c0
   18075339f:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807533a6:	00 
   1807533a7:	74 0e                	je     0x1807533b7
   1807533a9:	33 d2                	xor    edx,edx
   1807533ab:	48 8b cb             	mov    rcx,rbx
   1807533ae:	e8 ed a6 15 02       	call   0x1828adaa0
   1807533b3:	84 c0                	test   al,al
   1807533b5:	74 2c                	je     0x1807533e3
   1807533b7:	48 8d 05 92 92 3d 02 	lea    rax,[rip+0x23d9292]        # 0x182b2c650
   1807533be:	48 c7 45 f0 26 dd af 	mov    QWORD PTR [rbp-0x10],0xffffffffb4afdd26
   1807533c5:	b4 
   1807533c6:	4c 8d 4e 24          	lea    r9,[rsi+0x24]
   1807533ca:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807533ce:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807533d2:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807533d7:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807533db:	48 8b cb             	mov    rcx,rbx
   1807533de:	e8 dd 23 af ff       	call   0x1802457c0
   1807533e3:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807533ea:	00 
   1807533eb:	74 0e                	je     0x1807533fb
   1807533ed:	33 d2                	xor    edx,edx
   1807533ef:	48 8b cb             	mov    rcx,rbx
   1807533f2:	e8 a9 a6 15 02       	call   0x1828adaa0
   1807533f7:	84 c0                	test   al,al
   1807533f9:	74 32                	je     0x18075342d
   1807533fb:	48 8d 05 6e 92 3d 02 	lea    rax,[rip+0x23d926e]        # 0x182b2c670
   180753402:	c7 45 f0 0b 03 9e 65 	mov    DWORD PTR [rbp-0x10],0x659e030b
   180753409:	4c 8d 4e 28          	lea    r9,[rsi+0x28]
   18075340d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753411:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753415:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   18075341c:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753420:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753425:	48 8b cb             	mov    rcx,rbx
   180753428:	e8 93 23 af ff       	call   0x1802457c0
   18075342d:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753434:	00 
   180753435:	74 0e                	je     0x180753445
   180753437:	33 d2                	xor    edx,edx
   180753439:	48 8b cb             	mov    rcx,rbx
   18075343c:	e8 5f a6 15 02       	call   0x1828adaa0
   180753441:	84 c0                	test   al,al
   180753443:	74 32                	je     0x180753477
   180753445:	48 8d 05 34 92 3d 02 	lea    rax,[rip+0x23d9234]        # 0x182b2c680
   18075344c:	c7 45 f0 71 ca 2a 5c 	mov    DWORD PTR [rbp-0x10],0x5c2aca71
   180753453:	4c 8d 4e 2c          	lea    r9,[rsi+0x2c]
   180753457:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075345b:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   18075345f:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753466:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075346a:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   18075346f:	48 8b cb             	mov    rcx,rbx
   180753472:	e8 49 23 af ff       	call   0x1802457c0
   180753477:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075347e:	00 
   18075347f:	74 0e                	je     0x18075348f
   180753481:	33 d2                	xor    edx,edx
   180753483:	48 8b cb             	mov    rcx,rbx
   180753486:	e8 15 a6 15 02       	call   0x1828adaa0
   18075348b:	84 c0                	test   al,al
   18075348d:	74 2c                	je     0x1807534bb
   18075348f:	48 8d 05 02 92 3d 02 	lea    rax,[rip+0x23d9202]        # 0x182b2c698
   180753496:	48 c7 45 f0 2c ce ea 	mov    QWORD PTR [rbp-0x10],0xffffffffaceace2c
   18075349d:	ac 
   18075349e:	4c 8d 4e 30          	lea    r9,[rsi+0x30]
   1807534a2:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807534a6:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807534aa:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807534af:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807534b3:	48 8b cb             	mov    rcx,rbx
   1807534b6:	e8 05 23 af ff       	call   0x1802457c0
   1807534bb:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807534c2:	00 
   1807534c3:	74 0e                	je     0x1807534d3
   1807534c5:	33 d2                	xor    edx,edx
   1807534c7:	48 8b cb             	mov    rcx,rbx
   1807534ca:	e8 d1 a5 15 02       	call   0x1828adaa0
   1807534cf:	84 c0                	test   al,al
   1807534d1:	74 32                	je     0x180753505
   1807534d3:	48 8d 05 d6 91 3d 02 	lea    rax,[rip+0x23d91d6]        # 0x182b2c6b0
   1807534da:	c7 45 f0 19 41 1e 7a 	mov    DWORD PTR [rbp-0x10],0x7a1e4119
   1807534e1:	4c 8d 4e 34          	lea    r9,[rsi+0x34]
   1807534e5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807534e9:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807534ed:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   1807534f4:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807534f8:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807534fd:	48 8b cb             	mov    rcx,rbx
   180753500:	e8 bb 22 af ff       	call   0x1802457c0
   180753505:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075350c:	00 
   18075350d:	74 0e                	je     0x18075351d
   18075350f:	33 d2                	xor    edx,edx
   180753511:	48 8b cb             	mov    rcx,rbx
   180753514:	e8 87 a5 15 02       	call   0x1828adaa0
   180753519:	84 c0                	test   al,al
   18075351b:	74 32                	je     0x18075354f
   18075351d:	48 8d 05 b4 91 3d 02 	lea    rax,[rip+0x23d91b4]        # 0x182b2c6d8
   180753524:	c7 45 f0 6c 9f eb 42 	mov    DWORD PTR [rbp-0x10],0x42eb9f6c
   18075352b:	4c 8d 4e 38          	lea    r9,[rsi+0x38]
   18075352f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753533:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753537:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   18075353e:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753542:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753547:	48 8b cb             	mov    rcx,rbx
   18075354a:	e8 71 22 af ff       	call   0x1802457c0
   18075354f:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753556:	00 
   180753557:	74 0e                	je     0x180753567
   180753559:	33 d2                	xor    edx,edx
   18075355b:	48 8b cb             	mov    rcx,rbx
   18075355e:	e8 3d a5 15 02       	call   0x1828adaa0
   180753563:	84 c0                	test   al,al
   180753565:	74 32                	je     0x180753599
   180753567:	48 8d 05 92 91 3d 02 	lea    rax,[rip+0x23d9192]        # 0x182b2c700
   18075356e:	c7 45 f0 27 c1 dd 24 	mov    DWORD PTR [rbp-0x10],0x24ddc127
   180753575:	4c 8d 4e 3c          	lea    r9,[rsi+0x3c]
   180753579:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075357d:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753581:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753588:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075358c:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753591:	48 8b cb             	mov    rcx,rbx
   180753594:	e8 27 22 af ff       	call   0x1802457c0
   180753599:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807535a0:	00 
   1807535a1:	74 0e                	je     0x1807535b1
   1807535a3:	33 d2                	xor    edx,edx
   1807535a5:	48 8b cb             	mov    rcx,rbx
   1807535a8:	e8 f3 a4 15 02       	call   0x1828adaa0
   1807535ad:	84 c0                	test   al,al
   1807535af:	74 32                	je     0x1807535e3
   1807535b1:	48 8d 05 60 91 3d 02 	lea    rax,[rip+0x23d9160]        # 0x182b2c718
   1807535b8:	c7 45 f0 b0 3f 24 17 	mov    DWORD PTR [rbp-0x10],0x17243fb0
   1807535bf:	4c 8d 4e 40          	lea    r9,[rsi+0x40]
   1807535c3:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807535c7:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807535cb:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   1807535d2:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807535d6:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807535db:	48 8b cb             	mov    rcx,rbx
   1807535de:	e8 dd 21 af ff       	call   0x1802457c0
   1807535e3:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807535ea:	00 
   1807535eb:	74 0e                	je     0x1807535fb
   1807535ed:	33 d2                	xor    edx,edx
   1807535ef:	48 8b cb             	mov    rcx,rbx
   1807535f2:	e8 a9 a4 15 02       	call   0x1828adaa0
   1807535f7:	84 c0                	test   al,al
   1807535f9:	74 2c                	je     0x180753627
   1807535fb:	48 8d 05 2e 91 3d 02 	lea    rax,[rip+0x23d912e]        # 0x182b2c730
   180753602:	48 c7 45 f0 e6 aa b8 	mov    QWORD PTR [rbp-0x10],0xffffffffe8b8aae6
   180753609:	e8 
   18075360a:	4c 8d 4e 44          	lea    r9,[rsi+0x44]
   18075360e:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753612:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753616:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   18075361b:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075361f:	48 8b cb             	mov    rcx,rbx
   180753622:	e8 f9 30 af ff       	call   0x180246720
   180753627:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075362e:	00 
   18075362f:	74 0e                	je     0x18075363f
   180753631:	33 d2                	xor    edx,edx
   180753633:	48 8b cb             	mov    rcx,rbx
   180753636:	e8 65 a4 15 02       	call   0x1828adaa0
   18075363b:	84 c0                	test   al,al
   18075363d:	74 32                	je     0x180753671
   18075363f:	48 8d 05 02 91 3d 02 	lea    rax,[rip+0x23d9102]        # 0x182b2c748
   180753646:	c7 45 f0 13 59 23 6e 	mov    DWORD PTR [rbp-0x10],0x6e235913
   18075364d:	4c 8d 4e 48          	lea    r9,[rsi+0x48]
   180753651:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753655:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753659:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753660:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753664:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753669:	48 8b cb             	mov    rcx,rbx
   18075366c:	e8 4f 21 af ff       	call   0x1802457c0
   180753671:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753678:	00 
   180753679:	74 0e                	je     0x180753689
   18075367b:	33 d2                	xor    edx,edx
   18075367d:	48 8b cb             	mov    rcx,rbx
   180753680:	e8 1b a4 15 02       	call   0x1828adaa0
   180753685:	84 c0                	test   al,al
   180753687:	74 32                	je     0x1807536bb
   180753689:	48 8d 05 d0 90 3d 02 	lea    rax,[rip+0x23d90d0]        # 0x182b2c760
   180753690:	c7 45 f0 d8 65 64 7e 	mov    DWORD PTR [rbp-0x10],0x7e6465d8
   180753697:	4c 8d 4e 4c          	lea    r9,[rsi+0x4c]
   18075369b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075369f:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807536a3:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   1807536aa:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807536ae:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807536b3:	48 8b cb             	mov    rcx,rbx
   1807536b6:	e8 05 21 af ff       	call   0x1802457c0
   1807536bb:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807536c2:	00 
   1807536c3:	74 0e                	je     0x1807536d3
   1807536c5:	33 d2                	xor    edx,edx
   1807536c7:	48 8b cb             	mov    rcx,rbx
   1807536ca:	e8 d1 a3 15 02       	call   0x1828adaa0
   1807536cf:	84 c0                	test   al,al
   1807536d1:	74 2c                	je     0x1807536ff
   1807536d3:	48 8d 05 a6 90 3d 02 	lea    rax,[rip+0x23d90a6]        # 0x182b2c780
   1807536da:	48 c7 45 f0 a4 8c 81 	mov    QWORD PTR [rbp-0x10],0xffffffffce818ca4
   1807536e1:	ce 
   1807536e2:	4c 8d 4e 50          	lea    r9,[rsi+0x50]
   1807536e6:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807536ea:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807536ee:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807536f3:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807536f7:	48 8b cb             	mov    rcx,rbx
   1807536fa:	e8 c1 20 af ff       	call   0x1802457c0
   1807536ff:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753706:	00 
   180753707:	74 0e                	je     0x180753717
   180753709:	33 d2                	xor    edx,edx
   18075370b:	48 8b cb             	mov    rcx,rbx
   18075370e:	e8 8d a3 15 02       	call   0x1828adaa0
   180753713:	84 c0                	test   al,al
   180753715:	74 32                	je     0x180753749
   180753717:	48 8d 05 82 90 3d 02 	lea    rax,[rip+0x23d9082]        # 0x182b2c7a0
   18075371e:	c7 45 f0 6a f9 f8 04 	mov    DWORD PTR [rbp-0x10],0x4f8f96a
   180753725:	4c 8d 4e 54          	lea    r9,[rsi+0x54]
   180753729:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075372d:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753731:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753738:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075373c:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753741:	48 8b cb             	mov    rcx,rbx
   180753744:	e8 77 20 af ff       	call   0x1802457c0
   180753749:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753750:	00 
   180753751:	74 0e                	je     0x180753761
   180753753:	33 d2                	xor    edx,edx
   180753755:	48 8b cb             	mov    rcx,rbx
   180753758:	e8 43 a3 15 02       	call   0x1828adaa0
   18075375d:	84 c0                	test   al,al
   18075375f:	74 32                	je     0x180753793
   180753761:	48 8d 05 60 90 3d 02 	lea    rax,[rip+0x23d9060]        # 0x182b2c7c8
   180753768:	c7 45 f0 db 89 c0 5e 	mov    DWORD PTR [rbp-0x10],0x5ec089db
   18075376f:	4c 8d 4e 58          	lea    r9,[rsi+0x58]
   180753773:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753777:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   18075377b:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753782:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753786:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   18075378b:	48 8b cb             	mov    rcx,rbx
   18075378e:	e8 2d 20 af ff       	call   0x1802457c0
   180753793:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075379a:	00 
   18075379b:	74 0e                	je     0x1807537ab
   18075379d:	33 d2                	xor    edx,edx
   18075379f:	48 8b cb             	mov    rcx,rbx
   1807537a2:	e8 f9 a2 15 02       	call   0x1828adaa0
   1807537a7:	84 c0                	test   al,al
   1807537a9:	74 2c                	je     0x1807537d7
   1807537ab:	48 8d 05 46 90 3d 02 	lea    rax,[rip+0x23d9046]        # 0x182b2c7f8
   1807537b2:	48 c7 45 f0 a9 07 25 	mov    QWORD PTR [rbp-0x10],0xfffffffff42507a9
   1807537b9:	f4 
   1807537ba:	4c 8d 4e 5c          	lea    r9,[rsi+0x5c]
   1807537be:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807537c2:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807537c6:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807537cb:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807537cf:	48 8b cb             	mov    rcx,rbx
   1807537d2:	e8 e9 1f af ff       	call   0x1802457c0
   1807537d7:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807537de:	00 
   1807537df:	74 0e                	je     0x1807537ef
   1807537e1:	33 d2                	xor    edx,edx
   1807537e3:	48 8b cb             	mov    rcx,rbx
   1807537e6:	e8 b5 a2 15 02       	call   0x1828adaa0
   1807537eb:	84 c0                	test   al,al
   1807537ed:	74 2c                	je     0x18075381b
   1807537ef:	48 8d 05 2a 90 3d 02 	lea    rax,[rip+0x23d902a]        # 0x182b2c820
   1807537f6:	48 c7 45 f0 ea 5d c0 	mov    QWORD PTR [rbp-0x10],0xffffffffe9c05dea
   1807537fd:	e9 
   1807537fe:	4c 8d 4e 60          	lea    r9,[rsi+0x60]
   180753802:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753806:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   18075380a:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   18075380f:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753813:	48 8b cb             	mov    rcx,rbx
   180753816:	e8 a5 1f af ff       	call   0x1802457c0
   18075381b:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753822:	00 
   180753823:	74 0e                	je     0x180753833
   180753825:	33 d2                	xor    edx,edx
   180753827:	48 8b cb             	mov    rcx,rbx
   18075382a:	e8 71 a2 15 02       	call   0x1828adaa0
   18075382f:	84 c0                	test   al,al
   180753831:	74 2c                	je     0x18075385f
   180753833:	48 8d 05 f6 8f 3d 02 	lea    rax,[rip+0x23d8ff6]        # 0x182b2c830
   18075383a:	48 c7 45 f0 4d c5 75 	mov    QWORD PTR [rbp-0x10],0xffffffffd275c54d
   180753841:	d2 
   180753842:	4c 8d 4e 64          	lea    r9,[rsi+0x64]
   180753846:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075384a:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   18075384e:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753853:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753857:	48 8b cb             	mov    rcx,rbx
   18075385a:	e8 61 1f af ff       	call   0x1802457c0
   18075385f:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753866:	00 
   180753867:	74 0e                	je     0x180753877
   180753869:	33 d2                	xor    edx,edx
   18075386b:	48 8b cb             	mov    rcx,rbx
   18075386e:	e8 2d a2 15 02       	call   0x1828adaa0
   180753873:	84 c0                	test   al,al
   180753875:	74 32                	je     0x1807538a9
   180753877:	48 8d 05 d2 8f 3d 02 	lea    rax,[rip+0x23d8fd2]        # 0x182b2c850
   18075387e:	c7 45 f0 da ee 34 7c 	mov    DWORD PTR [rbp-0x10],0x7c34eeda
   180753885:	4c 8d 4e 68          	lea    r9,[rsi+0x68]
   180753889:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075388d:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753891:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753898:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075389c:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807538a1:	48 8b cb             	mov    rcx,rbx
   1807538a4:	e8 17 1f af ff       	call   0x1802457c0
   1807538a9:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807538b0:	00 
   1807538b1:	74 0e                	je     0x1807538c1
   1807538b3:	33 d2                	xor    edx,edx
   1807538b5:	48 8b cb             	mov    rcx,rbx
   1807538b8:	e8 e3 a1 15 02       	call   0x1828adaa0
   1807538bd:	84 c0                	test   al,al
   1807538bf:	74 2c                	je     0x1807538ed
   1807538c1:	48 8d 05 a8 8f 3d 02 	lea    rax,[rip+0x23d8fa8]        # 0x182b2c870
   1807538c8:	48 c7 45 f0 32 83 cb 	mov    QWORD PTR [rbp-0x10],0xfffffffff4cb8332
   1807538cf:	f4 
   1807538d0:	4c 8d 4e 6c          	lea    r9,[rsi+0x6c]
   1807538d4:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807538d8:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807538dc:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807538e1:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807538e5:	48 8b cb             	mov    rcx,rbx
   1807538e8:	e8 d3 1e af ff       	call   0x1802457c0
   1807538ed:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807538f4:	00 
   1807538f5:	74 0e                	je     0x180753905
   1807538f7:	33 d2                	xor    edx,edx
   1807538f9:	48 8b cb             	mov    rcx,rbx
   1807538fc:	e8 9f a1 15 02       	call   0x1828adaa0
   180753901:	84 c0                	test   al,al
   180753903:	74 2c                	je     0x180753931
   180753905:	48 8d 05 7c 8f 3d 02 	lea    rax,[rip+0x23d8f7c]        # 0x182b2c888
   18075390c:	48 c7 45 f0 a0 48 56 	mov    QWORD PTR [rbp-0x10],0xffffffffa05648a0
   180753913:	a0 
   180753914:	4c 8d 4e 70          	lea    r9,[rsi+0x70]
   180753918:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075391c:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753920:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753925:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753929:	48 8b cb             	mov    rcx,rbx
   18075392c:	e8 8f 1e af ff       	call   0x1802457c0
   180753931:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753938:	00 
   180753939:	74 0e                	je     0x180753949
   18075393b:	33 d2                	xor    edx,edx
   18075393d:	48 8b cb             	mov    rcx,rbx
   180753940:	e8 5b a1 15 02       	call   0x1828adaa0
   180753945:	84 c0                	test   al,al
   180753947:	74 2c                	je     0x180753975
   180753949:	48 8d 05 50 8f 3d 02 	lea    rax,[rip+0x23d8f50]        # 0x182b2c8a0
   180753950:	48 c7 45 f0 40 74 ba 	mov    QWORD PTR [rbp-0x10],0xffffffffc7ba7440
   180753957:	c7 
   180753958:	4c 8d 4e 74          	lea    r9,[rsi+0x74]
   18075395c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753960:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753964:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753969:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075396d:	48 8b cb             	mov    rcx,rbx
   180753970:	e8 4b 1e af ff       	call   0x1802457c0
   180753975:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075397c:	00 
   18075397d:	74 0e                	je     0x18075398d
   18075397f:	33 d2                	xor    edx,edx
   180753981:	48 8b cb             	mov    rcx,rbx
   180753984:	e8 17 a1 15 02       	call   0x1828adaa0
   180753989:	84 c0                	test   al,al
   18075398b:	74 2c                	je     0x1807539b9
   18075398d:	48 8d 05 2c 8f 3d 02 	lea    rax,[rip+0x23d8f2c]        # 0x182b2c8c0
   180753994:	48 c7 45 f0 4a 1b 99 	mov    QWORD PTR [rbp-0x10],0xffffffff93991b4a
   18075399b:	93 
   18075399c:	4c 8d 4e 78          	lea    r9,[rsi+0x78]
   1807539a0:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807539a4:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807539a8:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807539ad:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807539b1:	48 8b cb             	mov    rcx,rbx
   1807539b4:	e8 07 1e af ff       	call   0x1802457c0
   1807539b9:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807539c0:	00 
   1807539c1:	74 0e                	je     0x1807539d1
   1807539c3:	33 d2                	xor    edx,edx
   1807539c5:	48 8b cb             	mov    rcx,rbx
   1807539c8:	e8 d3 a0 15 02       	call   0x1828adaa0
   1807539cd:	84 c0                	test   al,al
   1807539cf:	74 32                	je     0x180753a03
   1807539d1:	48 8d 05 f8 8e 3d 02 	lea    rax,[rip+0x23d8ef8]        # 0x182b2c8d0
   1807539d8:	c7 45 f0 83 f4 58 32 	mov    DWORD PTR [rbp-0x10],0x3258f483
   1807539df:	4c 8d 4e 7c          	lea    r9,[rsi+0x7c]
   1807539e3:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807539e7:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807539eb:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   1807539f2:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807539f6:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807539fb:	48 8b cb             	mov    rcx,rbx
   1807539fe:	e8 bd 1d af ff       	call   0x1802457c0
   180753a03:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753a0a:	00 
   180753a0b:	74 0e                	je     0x180753a1b
   180753a0d:	33 d2                	xor    edx,edx
   180753a0f:	48 8b cb             	mov    rcx,rbx
   180753a12:	e8 89 a0 15 02       	call   0x1828adaa0
   180753a17:	84 c0                	test   al,al
   180753a19:	74 2f                	je     0x180753a4a
   180753a1b:	48 8d 05 c6 8e 3d 02 	lea    rax,[rip+0x23d8ec6]        # 0x182b2c8e8
   180753a22:	48 c7 45 f0 03 2d 25 	mov    QWORD PTR [rbp-0x10],0xffffffff8d252d03
   180753a29:	8d 
   180753a2a:	4c 8d 8e 80 00 00 00 	lea    r9,[rsi+0x80]
   180753a31:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753a35:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753a39:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753a3e:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753a42:	48 8b cb             	mov    rcx,rbx
   180753a45:	e8 76 1d af ff       	call   0x1802457c0
   180753a4a:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753a51:	00 
   180753a52:	74 0e                	je     0x180753a62
   180753a54:	33 d2                	xor    edx,edx
   180753a56:	48 8b cb             	mov    rcx,rbx
   180753a59:	e8 42 a0 15 02       	call   0x1828adaa0
   180753a5e:	84 c0                	test   al,al
   180753a60:	74 2f                	je     0x180753a91
   180753a62:	48 8d 05 97 8e 3d 02 	lea    rax,[rip+0x23d8e97]        # 0x182b2c900
   180753a69:	48 c7 45 f0 2c 33 f7 	mov    QWORD PTR [rbp-0x10],0xffffffffd3f7332c
   180753a70:	d3 
   180753a71:	4c 8d 8e 84 00 00 00 	lea    r9,[rsi+0x84]
   180753a78:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753a7c:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753a80:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753a85:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753a89:	48 8b cb             	mov    rcx,rbx
   180753a8c:	e8 2f 1d af ff       	call   0x1802457c0
   180753a91:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753a98:	00 
   180753a99:	74 0e                	je     0x180753aa9
   180753a9b:	33 d2                	xor    edx,edx
   180753a9d:	48 8b cb             	mov    rcx,rbx
   180753aa0:	e8 fb 9f 15 02       	call   0x1828adaa0
   180753aa5:	84 c0                	test   al,al
   180753aa7:	74 35                	je     0x180753ade
   180753aa9:	48 8d 05 78 8e 3d 02 	lea    rax,[rip+0x23d8e78]        # 0x182b2c928
   180753ab0:	c7 45 f0 ba 87 56 16 	mov    DWORD PTR [rbp-0x10],0x165687ba
   180753ab7:	4c 8d 8e 88 00 00 00 	lea    r9,[rsi+0x88]
   180753abe:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753ac2:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753ac6:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753acd:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753ad1:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753ad6:	48 8b cb             	mov    rcx,rbx
   180753ad9:	e8 e2 1c af ff       	call   0x1802457c0
   180753ade:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753ae5:	00 
   180753ae6:	74 0e                	je     0x180753af6
   180753ae8:	33 d2                	xor    edx,edx
   180753aea:	48 8b cb             	mov    rcx,rbx
   180753aed:	e8 ae 9f 15 02       	call   0x1828adaa0
   180753af2:	84 c0                	test   al,al
   180753af4:	74 35                	je     0x180753b2b
   180753af6:	48 8d 05 43 8e 3d 02 	lea    rax,[rip+0x23d8e43]        # 0x182b2c940
   180753afd:	c7 45 f0 c4 f8 02 67 	mov    DWORD PTR [rbp-0x10],0x6702f8c4
   180753b04:	4c 8d 8e 8c 00 00 00 	lea    r9,[rsi+0x8c]
   180753b0b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753b0f:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753b13:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753b1a:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753b1e:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753b23:	48 8b cb             	mov    rcx,rbx
   180753b26:	e8 95 1c af ff       	call   0x1802457c0
   180753b2b:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753b32:	00 
   180753b33:	74 0e                	je     0x180753b43
   180753b35:	33 d2                	xor    edx,edx
   180753b37:	48 8b cb             	mov    rcx,rbx
   180753b3a:	e8 61 9f 15 02       	call   0x1828adaa0
   180753b3f:	84 c0                	test   al,al
   180753b41:	74 2f                	je     0x180753b72
   180753b43:	48 8d 05 0e 8e 3d 02 	lea    rax,[rip+0x23d8e0e]        # 0x182b2c958
   180753b4a:	48 c7 45 f0 3b 86 fa 	mov    QWORD PTR [rbp-0x10],0xffffffffddfa863b
   180753b51:	dd 
   180753b52:	4c 8d 8e 90 00 00 00 	lea    r9,[rsi+0x90]
   180753b59:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753b5d:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753b61:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753b66:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753b6a:	48 8b cb             	mov    rcx,rbx
   180753b6d:	e8 ae 2b af ff       	call   0x180246720
   180753b72:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753b79:	00 
   180753b7a:	74 0e                	je     0x180753b8a
   180753b7c:	33 d2                	xor    edx,edx
   180753b7e:	48 8b cb             	mov    rcx,rbx
   180753b81:	e8 1a 9f 15 02       	call   0x1828adaa0
   180753b86:	84 c0                	test   al,al
   180753b88:	74 2f                	je     0x180753bb9
   180753b8a:	48 8d 05 d7 8d 3d 02 	lea    rax,[rip+0x23d8dd7]        # 0x182b2c968
   180753b91:	48 c7 45 f0 91 22 21 	mov    QWORD PTR [rbp-0x10],0xffffffffa3212291
   180753b98:	a3 
   180753b99:	4c 8d 8e 91 00 00 00 	lea    r9,[rsi+0x91]
   180753ba0:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753ba4:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753ba8:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753bad:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753bb1:	48 8b cb             	mov    rcx,rbx
   180753bb4:	e8 67 2b af ff       	call   0x180246720
   180753bb9:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753bc0:	00 
   180753bc1:	74 0e                	je     0x180753bd1
   180753bc3:	33 d2                	xor    edx,edx
   180753bc5:	48 8b cb             	mov    rcx,rbx
   180753bc8:	e8 d3 9e 15 02       	call   0x1828adaa0
   180753bcd:	84 c0                	test   al,al
   180753bcf:	74 35                	je     0x180753c06
   180753bd1:	48 8d 05 a8 8d 3d 02 	lea    rax,[rip+0x23d8da8]        # 0x182b2c980
   180753bd8:	c7 45 f0 d1 fe 9a 30 	mov    DWORD PTR [rbp-0x10],0x309afed1
   180753bdf:	4c 8d 8e 94 00 00 00 	lea    r9,[rsi+0x94]
   180753be6:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753bea:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753bee:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753bf5:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753bf9:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753bfe:	48 8b cb             	mov    rcx,rbx
   180753c01:	e8 ba 1b af ff       	call   0x1802457c0
   180753c06:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753c0d:	00 
   180753c0e:	74 0e                	je     0x180753c1e
   180753c10:	33 d2                	xor    edx,edx
   180753c12:	48 8b cb             	mov    rcx,rbx
   180753c15:	e8 86 9e 15 02       	call   0x1828adaa0
   180753c1a:	84 c0                	test   al,al
   180753c1c:	74 2f                	je     0x180753c4d
   180753c1e:	48 8d 05 6b 8d 3d 02 	lea    rax,[rip+0x23d8d6b]        # 0x182b2c990
   180753c25:	48 c7 45 f0 6e 1d c5 	mov    QWORD PTR [rbp-0x10],0xffffffff87c51d6e
   180753c2c:	87 
   180753c2d:	4c 8d 8e 98 00 00 00 	lea    r9,[rsi+0x98]
   180753c34:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753c38:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753c3c:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753c41:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753c45:	48 8b cb             	mov    rcx,rbx
   180753c48:	e8 73 1b af ff       	call   0x1802457c0
   180753c4d:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753c54:	00 
   180753c55:	74 0e                	je     0x180753c65
   180753c57:	33 d2                	xor    edx,edx
   180753c59:	48 8b cb             	mov    rcx,rbx
   180753c5c:	e8 3f 9e 15 02       	call   0x1828adaa0
   180753c61:	84 c0                	test   al,al
   180753c63:	74 2f                	je     0x180753c94
   180753c65:	48 8d 05 44 8d 3d 02 	lea    rax,[rip+0x23d8d44]        # 0x182b2c9b0
   180753c6c:	48 c7 45 f0 f7 7a 4c 	mov    QWORD PTR [rbp-0x10],0xffffffffa54c7af7
   180753c73:	a5 
   180753c74:	4c 8d 8e 9c 00 00 00 	lea    r9,[rsi+0x9c]
   180753c7b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753c7f:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753c83:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753c88:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753c8c:	48 8b cb             	mov    rcx,rbx
   180753c8f:	e8 2c 1b af ff       	call   0x1802457c0
   180753c94:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753c9b:	00 
   180753c9c:	74 0e                	je     0x180753cac
   180753c9e:	33 d2                	xor    edx,edx
   180753ca0:	48 8b cb             	mov    rcx,rbx
   180753ca3:	e8 f8 9d 15 02       	call   0x1828adaa0
   180753ca8:	84 c0                	test   al,al
   180753caa:	74 2f                	je     0x180753cdb
   180753cac:	48 8d 05 0d 8d 3d 02 	lea    rax,[rip+0x23d8d0d]        # 0x182b2c9c0
   180753cb3:	48 c7 45 f0 46 a3 79 	mov    QWORD PTR [rbp-0x10],0xfffffffff879a346
   180753cba:	f8 
   180753cbb:	4c 8d 8e a0 00 00 00 	lea    r9,[rsi+0xa0]
   180753cc2:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753cc6:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753cca:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753ccf:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753cd3:	48 8b cb             	mov    rcx,rbx
   180753cd6:	e8 45 2a af ff       	call   0x180246720
   180753cdb:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753ce2:	00 
   180753ce3:	74 0e                	je     0x180753cf3
   180753ce5:	33 d2                	xor    edx,edx
   180753ce7:	48 8b cb             	mov    rcx,rbx
   180753cea:	e8 b1 9d 15 02       	call   0x1828adaa0
   180753cef:	84 c0                	test   al,al
   180753cf1:	74 35                	je     0x180753d28
   180753cf3:	48 8d 05 d6 8c 3d 02 	lea    rax,[rip+0x23d8cd6]        # 0x182b2c9d0
   180753cfa:	c7 45 f0 d8 db e7 66 	mov    DWORD PTR [rbp-0x10],0x66e7dbd8
   180753d01:	4c 8d 8e a1 00 00 00 	lea    r9,[rsi+0xa1]
   180753d08:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753d0c:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753d10:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753d17:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753d1b:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753d20:	48 8b cb             	mov    rcx,rbx
   180753d23:	e8 f8 29 af ff       	call   0x180246720
   180753d28:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753d2f:	00 
   180753d30:	74 0e                	je     0x180753d40
   180753d32:	33 d2                	xor    edx,edx
   180753d34:	48 8b cb             	mov    rcx,rbx
   180753d37:	e8 64 9d 15 02       	call   0x1828adaa0
   180753d3c:	84 c0                	test   al,al
   180753d3e:	74 2f                	je     0x180753d6f
   180753d40:	48 8d 05 99 8c 3d 02 	lea    rax,[rip+0x23d8c99]        # 0x182b2c9e0
   180753d47:	48 c7 45 f0 8b 7c 8c 	mov    QWORD PTR [rbp-0x10],0xfffffffff68c7c8b
   180753d4e:	f6 
   180753d4f:	4c 8d 8e a4 00 00 00 	lea    r9,[rsi+0xa4]
   180753d56:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753d5a:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753d5e:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753d63:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753d67:	48 8b cb             	mov    rcx,rbx
   180753d6a:	e8 11 19 af ff       	call   0x180245680
   180753d6f:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753d76:	00 
   180753d77:	74 0e                	je     0x180753d87
   180753d79:	33 d2                	xor    edx,edx
   180753d7b:	48 8b cb             	mov    rcx,rbx
   180753d7e:	e8 1d 9d 15 02       	call   0x1828adaa0
   180753d83:	84 c0                	test   al,al
   180753d85:	74 35                	je     0x180753dbc
   180753d87:	48 8d 05 6a 8c 3d 02 	lea    rax,[rip+0x23d8c6a]        # 0x182b2c9f8
   180753d8e:	c7 45 f0 b8 9a 4e 23 	mov    DWORD PTR [rbp-0x10],0x234e9ab8
   180753d95:	4c 8d 8e a8 00 00 00 	lea    r9,[rsi+0xa8]
   180753d9c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753da0:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753da4:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753dab:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753daf:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753db4:	48 8b cb             	mov    rcx,rbx
   180753db7:	e8 04 1a af ff       	call   0x1802457c0
   180753dbc:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753dc3:	00 
   180753dc4:	74 0e                	je     0x180753dd4
   180753dc6:	33 d2                	xor    edx,edx
   180753dc8:	48 8b cb             	mov    rcx,rbx
   180753dcb:	e8 d0 9c 15 02       	call   0x1828adaa0
   180753dd0:	84 c0                	test   al,al
   180753dd2:	74 2f                	je     0x180753e03
   180753dd4:	48 8d 05 35 8c 3d 02 	lea    rax,[rip+0x23d8c35]        # 0x182b2ca10
   180753ddb:	48 c7 45 f0 7f a8 5a 	mov    QWORD PTR [rbp-0x10],0xfffffffff45aa87f
   180753de2:	f4 
   180753de3:	4c 8d 8e ac 00 00 00 	lea    r9,[rsi+0xac]
   180753dea:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753dee:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753df2:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753df7:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753dfb:	48 8b cb             	mov    rcx,rbx
   180753dfe:	e8 bd 19 af ff       	call   0x1802457c0
   180753e03:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753e0a:	00 
   180753e0b:	74 0e                	je     0x180753e1b
   180753e0d:	33 d2                	xor    edx,edx
   180753e0f:	48 8b cb             	mov    rcx,rbx
   180753e12:	e8 89 9c 15 02       	call   0x1828adaa0
   180753e17:	84 c0                	test   al,al
   180753e19:	74 35                	je     0x180753e50
   180753e1b:	48 8d 05 fe 8b 3d 02 	lea    rax,[rip+0x23d8bfe]        # 0x182b2ca20
   180753e22:	c7 45 f0 6c cc 86 5d 	mov    DWORD PTR [rbp-0x10],0x5d86cc6c
   180753e29:	4c 8d 8e b0 00 00 00 	lea    r9,[rsi+0xb0]
   180753e30:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753e34:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753e38:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753e3f:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753e43:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753e48:	48 8b cb             	mov    rcx,rbx
   180753e4b:	e8 70 19 af ff       	call   0x1802457c0
   180753e50:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753e57:	00 
   180753e58:	74 0e                	je     0x180753e68
   180753e5a:	33 d2                	xor    edx,edx
   180753e5c:	48 8b cb             	mov    rcx,rbx
   180753e5f:	e8 3c 9c 15 02       	call   0x1828adaa0
   180753e64:	84 c0                	test   al,al
   180753e66:	74 35                	je     0x180753e9d
   180753e68:	48 8d 05 c9 8b 3d 02 	lea    rax,[rip+0x23d8bc9]        # 0x182b2ca38
   180753e6f:	c7 45 f0 98 0d 6e 5c 	mov    DWORD PTR [rbp-0x10],0x5c6e0d98
   180753e76:	4c 8d 8e b4 00 00 00 	lea    r9,[rsi+0xb4]
   180753e7d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753e81:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753e85:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753e8c:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753e90:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753e95:	48 8b cb             	mov    rcx,rbx
   180753e98:	e8 23 19 af ff       	call   0x1802457c0
   180753e9d:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753ea4:	00 
   180753ea5:	74 0e                	je     0x180753eb5
   180753ea7:	33 d2                	xor    edx,edx
   180753ea9:	48 8b cb             	mov    rcx,rbx
   180753eac:	e8 ef 9b 15 02       	call   0x1828adaa0
   180753eb1:	84 c0                	test   al,al
   180753eb3:	74 35                	je     0x180753eea
   180753eb5:	48 8d 05 94 8b 3d 02 	lea    rax,[rip+0x23d8b94]        # 0x182b2ca50
   180753ebc:	c7 45 f0 d7 30 de 08 	mov    DWORD PTR [rbp-0x10],0x8de30d7
   180753ec3:	4c 8d 8e b8 00 00 00 	lea    r9,[rsi+0xb8]
   180753eca:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753ece:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753ed2:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753ed9:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753edd:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753ee2:	48 8b cb             	mov    rcx,rbx
   180753ee5:	e8 d6 18 af ff       	call   0x1802457c0
   180753eea:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753ef1:	00 
   180753ef2:	74 0e                	je     0x180753f02
   180753ef4:	33 d2                	xor    edx,edx
   180753ef6:	48 8b cb             	mov    rcx,rbx
   180753ef9:	e8 a2 9b 15 02       	call   0x1828adaa0
   180753efe:	84 c0                	test   al,al
   180753f00:	74 2f                	je     0x180753f31
   180753f02:	48 8d 05 67 8b 3d 02 	lea    rax,[rip+0x23d8b67]        # 0x182b2ca70
   180753f09:	48 c7 45 f0 99 43 d8 	mov    QWORD PTR [rbp-0x10],0xffffffff9ed84399
   180753f10:	9e 
   180753f11:	4c 8d 8e bc 00 00 00 	lea    r9,[rsi+0xbc]
   180753f18:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753f1c:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753f20:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753f25:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753f29:	48 8b cb             	mov    rcx,rbx
   180753f2c:	e8 8f 18 af ff       	call   0x1802457c0
   180753f31:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753f38:	00 
   180753f39:	74 0e                	je     0x180753f49
   180753f3b:	33 d2                	xor    edx,edx
   180753f3d:	48 8b cb             	mov    rcx,rbx
   180753f40:	e8 5b 9b 15 02       	call   0x1828adaa0
   180753f45:	84 c0                	test   al,al
   180753f47:	74 2f                	je     0x180753f78
   180753f49:	48 8d 05 40 8b 3d 02 	lea    rax,[rip+0x23d8b40]        # 0x182b2ca90
   180753f50:	48 c7 45 f0 f7 44 d0 	mov    QWORD PTR [rbp-0x10],0xffffffffd6d044f7
   180753f57:	d6 
   180753f58:	4c 8d 8e c0 00 00 00 	lea    r9,[rsi+0xc0]
   180753f5f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753f63:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753f67:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753f6c:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753f70:	48 8b cb             	mov    rcx,rbx
   180753f73:	e8 48 18 af ff       	call   0x1802457c0
   180753f78:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753f7f:	00 
   180753f80:	74 0e                	je     0x180753f90
   180753f82:	33 d2                	xor    edx,edx
   180753f84:	48 8b cb             	mov    rcx,rbx
   180753f87:	e8 14 9b 15 02       	call   0x1828adaa0
   180753f8c:	84 c0                	test   al,al
   180753f8e:	74 35                	je     0x180753fc5
   180753f90:	48 8d 05 11 8b 3d 02 	lea    rax,[rip+0x23d8b11]        # 0x182b2caa8
   180753f97:	c7 45 f0 0d 03 17 5c 	mov    DWORD PTR [rbp-0x10],0x5c17030d
   180753f9e:	4c 8d 8e c4 00 00 00 	lea    r9,[rsi+0xc4]
   180753fa5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753fa9:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753fad:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180753fb4:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180753fb8:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180753fbd:	48 8b cb             	mov    rcx,rbx
   180753fc0:	e8 fb 17 af ff       	call   0x1802457c0
   180753fc5:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753fcc:	00 
   180753fcd:	74 0e                	je     0x180753fdd
   180753fcf:	33 d2                	xor    edx,edx
   180753fd1:	48 8b cb             	mov    rcx,rbx
   180753fd4:	e8 c7 9a 15 02       	call   0x1828adaa0
   180753fd9:	84 c0                	test   al,al
   180753fdb:	74 2f                	je     0x18075400c
   180753fdd:	48 8d 05 dc 8a 3d 02 	lea    rax,[rip+0x23d8adc]        # 0x182b2cac0
   180753fe4:	48 c7 45 f0 28 0a 83 	mov    QWORD PTR [rbp-0x10],0xffffffffa5830a28
   180753feb:	a5 
   180753fec:	4c 8d 8e c8 00 00 00 	lea    r9,[rsi+0xc8]
   180753ff3:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180753ff7:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180753ffb:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180754000:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180754004:	48 8b cb             	mov    rcx,rbx
   180754007:	e8 b4 17 af ff       	call   0x1802457c0
   18075400c:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180754013:	00 
   180754014:	74 0e                	je     0x180754024
   180754016:	33 d2                	xor    edx,edx
   180754018:	48 8b cb             	mov    rcx,rbx
   18075401b:	e8 80 9a 15 02       	call   0x1828adaa0
   180754020:	84 c0                	test   al,al
   180754022:	74 35                	je     0x180754059
   180754024:	48 8d 05 a5 8a 3d 02 	lea    rax,[rip+0x23d8aa5]        # 0x182b2cad0
   18075402b:	c7 45 f0 a8 c2 8a 14 	mov    DWORD PTR [rbp-0x10],0x148ac2a8
   180754032:	4c 8d 8e cc 00 00 00 	lea    r9,[rsi+0xcc]
   180754039:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075403d:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180754041:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180754048:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075404c:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180754051:	48 8b cb             	mov    rcx,rbx
   180754054:	e8 67 17 af ff       	call   0x1802457c0
   180754059:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180754060:	00 
   180754061:	74 0e                	je     0x180754071
   180754063:	33 d2                	xor    edx,edx
   180754065:	48 8b cb             	mov    rcx,rbx
   180754068:	e8 33 9a 15 02       	call   0x1828adaa0
   18075406d:	84 c0                	test   al,al
   18075406f:	74 35                	je     0x1807540a6
   180754071:	48 8d 05 68 8a 3d 02 	lea    rax,[rip+0x23d8a68]        # 0x182b2cae0
   180754078:	c7 45 f0 96 2a d1 11 	mov    DWORD PTR [rbp-0x10],0x11d12a96
   18075407f:	4c 8d 8e d0 00 00 00 	lea    r9,[rsi+0xd0]
   180754086:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075408a:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   18075408e:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180754095:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180754099:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   18075409e:	48 8b cb             	mov    rcx,rbx
   1807540a1:	e8 1a 17 af ff       	call   0x1802457c0
   1807540a6:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807540ad:	00 
   1807540ae:	74 0e                	je     0x1807540be
   1807540b0:	33 d2                	xor    edx,edx
   1807540b2:	48 8b cb             	mov    rcx,rbx
   1807540b5:	e8 e6 99 15 02       	call   0x1828adaa0
   1807540ba:	84 c0                	test   al,al
   1807540bc:	74 2f                	je     0x1807540ed
   1807540be:	48 8d 05 33 8a 3d 02 	lea    rax,[rip+0x23d8a33]        # 0x182b2caf8
   1807540c5:	48 c7 45 f0 ac 37 db 	mov    QWORD PTR [rbp-0x10],0xffffffff9cdb37ac
   1807540cc:	9c 
   1807540cd:	4c 8d 8e d4 00 00 00 	lea    r9,[rsi+0xd4]
   1807540d4:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807540d8:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807540dc:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807540e1:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807540e5:	48 8b cb             	mov    rcx,rbx
   1807540e8:	e8 d3 16 af ff       	call   0x1802457c0
   1807540ed:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807540f4:	00 
   1807540f5:	74 0e                	je     0x180754105
   1807540f7:	33 d2                	xor    edx,edx
   1807540f9:	48 8b cb             	mov    rcx,rbx
   1807540fc:	e8 9f 99 15 02       	call   0x1828adaa0
   180754101:	84 c0                	test   al,al
   180754103:	74 2f                	je     0x180754134
   180754105:	48 8d 05 fc 89 3d 02 	lea    rax,[rip+0x23d89fc]        # 0x182b2cb08
   18075410c:	48 c7 45 f0 90 84 50 	mov    QWORD PTR [rbp-0x10],0xffffffff84508490
   180754113:	84 
   180754114:	4c 8d 8e d8 00 00 00 	lea    r9,[rsi+0xd8]
   18075411b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075411f:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180754123:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180754128:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075412c:	48 8b cb             	mov    rcx,rbx
   18075412f:	e8 8c 16 af ff       	call   0x1802457c0
   180754134:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075413b:	00 
   18075413c:	74 0e                	je     0x18075414c
   18075413e:	33 d2                	xor    edx,edx
   180754140:	48 8b cb             	mov    rcx,rbx
   180754143:	e8 58 99 15 02       	call   0x1828adaa0
   180754148:	84 c0                	test   al,al
   18075414a:	74 35                	je     0x180754181
   18075414c:	48 8d 05 cd 89 3d 02 	lea    rax,[rip+0x23d89cd]        # 0x182b2cb20
   180754153:	c7 45 f0 76 0a 07 0f 	mov    DWORD PTR [rbp-0x10],0xf070a76
   18075415a:	4c 8d 8e dc 00 00 00 	lea    r9,[rsi+0xdc]
   180754161:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180754165:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180754169:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180754170:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180754174:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180754179:	48 8b cb             	mov    rcx,rbx
   18075417c:	e8 3f 16 af ff       	call   0x1802457c0
   180754181:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180754188:	00 
   180754189:	74 0e                	je     0x180754199
   18075418b:	33 d2                	xor    edx,edx
   18075418d:	48 8b cb             	mov    rcx,rbx
   180754190:	e8 0b 99 15 02       	call   0x1828adaa0
   180754195:	84 c0                	test   al,al
   180754197:	74 2f                	je     0x1807541c8
   180754199:	48 8d 05 98 89 3d 02 	lea    rax,[rip+0x23d8998]        # 0x182b2cb38
   1807541a0:	48 c7 45 f0 8f 1b 2f 	mov    QWORD PTR [rbp-0x10],0xffffffffc12f1b8f
   1807541a7:	c1 
   1807541a8:	4c 8d 8e e0 00 00 00 	lea    r9,[rsi+0xe0]
   1807541af:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807541b3:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807541b7:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807541bc:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807541c0:	48 8b cb             	mov    rcx,rbx
   1807541c3:	e8 f8 15 af ff       	call   0x1802457c0
   1807541c8:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807541cf:	00 
   1807541d0:	74 0e                	je     0x1807541e0
   1807541d2:	33 d2                	xor    edx,edx
   1807541d4:	48 8b cb             	mov    rcx,rbx
   1807541d7:	e8 c4 98 15 02       	call   0x1828adaa0
   1807541dc:	84 c0                	test   al,al
   1807541de:	74 35                	je     0x180754215
   1807541e0:	48 8d 05 71 89 3d 02 	lea    rax,[rip+0x23d8971]        # 0x182b2cb58
   1807541e7:	c7 45 f0 52 ab 43 19 	mov    DWORD PTR [rbp-0x10],0x1943ab52
   1807541ee:	4c 8d 8e e4 00 00 00 	lea    r9,[rsi+0xe4]
   1807541f5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807541f9:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807541fd:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180754204:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180754208:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   18075420d:	48 8b cb             	mov    rcx,rbx
   180754210:	e8 6b 14 af ff       	call   0x180245680
   180754215:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075421c:	00 
   18075421d:	74 0e                	je     0x18075422d
   18075421f:	33 d2                	xor    edx,edx
   180754221:	48 8b cb             	mov    rcx,rbx
   180754224:	e8 77 98 15 02       	call   0x1828adaa0
   180754229:	84 c0                	test   al,al
   18075422b:	74 35                	je     0x180754262
   18075422d:	48 8d 05 3c 89 3d 02 	lea    rax,[rip+0x23d893c]        # 0x182b2cb70
   180754234:	c7 45 f0 91 8f 94 7c 	mov    DWORD PTR [rbp-0x10],0x7c948f91
   18075423b:	4c 8d 8e e8 00 00 00 	lea    r9,[rsi+0xe8]
   180754242:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180754246:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   18075424a:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   180754251:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180754255:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   18075425a:	48 8b cb             	mov    rcx,rbx
   18075425d:	e8 1e 14 af ff       	call   0x180245680
   180754262:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180754269:	00 
   18075426a:	74 0e                	je     0x18075427a
   18075426c:	33 d2                	xor    edx,edx
   18075426e:	48 8b cb             	mov    rcx,rbx
   180754271:	e8 2a 98 15 02       	call   0x1828adaa0
   180754276:	84 c0                	test   al,al
   180754278:	74 35                	je     0x1807542af
   18075427a:	48 8d 05 07 89 3d 02 	lea    rax,[rip+0x23d8907]        # 0x182b2cb88
   180754281:	c7 45 f0 77 0b 53 0d 	mov    DWORD PTR [rbp-0x10],0xd530b77
   180754288:	4c 8d 8e ec 00 00 00 	lea    r9,[rsi+0xec]
   18075428f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180754293:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180754297:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   18075429e:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807542a2:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807542a7:	48 8b cb             	mov    rcx,rbx
   1807542aa:	e8 d1 13 af ff       	call   0x180245680
   1807542af:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807542b6:	00 
   1807542b7:	74 0e                	je     0x1807542c7
   1807542b9:	33 d2                	xor    edx,edx
   1807542bb:	48 8b cb             	mov    rcx,rbx
   1807542be:	e8 dd 97 15 02       	call   0x1828adaa0
   1807542c3:	84 c0                	test   al,al
   1807542c5:	74 2f                	je     0x1807542f6
   1807542c7:	48 8d 05 d2 88 3d 02 	lea    rax,[rip+0x23d88d2]        # 0x182b2cba0
   1807542ce:	48 c7 45 f0 d4 2e b9 	mov    QWORD PTR [rbp-0x10],0xffffffffc9b92ed4
   1807542d5:	c9 
   1807542d6:	4c 8d 8e f0 00 00 00 	lea    r9,[rsi+0xf0]
   1807542dd:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807542e1:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807542e5:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807542ea:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807542ee:	48 8b cb             	mov    rcx,rbx
   1807542f1:	e8 8a 13 af ff       	call   0x180245680
   1807542f6:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807542fd:	00 
   1807542fe:	74 0e                	je     0x18075430e
   180754300:	33 d2                	xor    edx,edx
   180754302:	48 8b cb             	mov    rcx,rbx
   180754305:	e8 96 97 15 02       	call   0x1828adaa0
   18075430a:	84 c0                	test   al,al
   18075430c:	74 2f                	je     0x18075433d
   18075430e:	48 8d 05 a3 88 3d 02 	lea    rax,[rip+0x23d88a3]        # 0x182b2cbb8
   180754315:	48 c7 45 f0 f6 6b e0 	mov    QWORD PTR [rbp-0x10],0xffffffff9fe06bf6
   18075431c:	9f 
   18075431d:	4c 8d 8e f4 00 00 00 	lea    r9,[rsi+0xf4]
   180754324:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180754328:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   18075432c:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180754331:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180754335:	48 8b cb             	mov    rcx,rbx
   180754338:	e8 43 13 af ff       	call   0x180245680
   18075433d:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180754344:	00 
   180754345:	74 0e                	je     0x180754355
   180754347:	33 d2                	xor    edx,edx
   180754349:	48 8b cb             	mov    rcx,rbx
   18075434c:	e8 4f 97 15 02       	call   0x1828adaa0
   180754351:	84 c0                	test   al,al
   180754353:	74 2f                	je     0x180754384
   180754355:	48 8d 05 74 88 3d 02 	lea    rax,[rip+0x23d8874]        # 0x182b2cbd0
   18075435c:	48 c7 45 f0 d5 25 5e 	mov    QWORD PTR [rbp-0x10],0xfffffffffc5e25d5
   180754363:	fc 
   180754364:	4c 8d 8e f8 00 00 00 	lea    r9,[rsi+0xf8]
   18075436b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075436f:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180754373:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180754378:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075437c:	48 8b cb             	mov    rcx,rbx
   18075437f:	e8 3c 14 af ff       	call   0x1802457c0
   180754384:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075438b:	00 
   18075438c:	74 0e                	je     0x18075439c
   18075438e:	33 d2                	xor    edx,edx
   180754390:	48 8b cb             	mov    rcx,rbx
   180754393:	e8 08 97 15 02       	call   0x1828adaa0
   180754398:	84 c0                	test   al,al
   18075439a:	74 35                	je     0x1807543d1
   18075439c:	48 8d 05 45 88 3d 02 	lea    rax,[rip+0x23d8845]        # 0x182b2cbe8
   1807543a3:	c7 45 f0 4e cf 1a 22 	mov    DWORD PTR [rbp-0x10],0x221acf4e
   1807543aa:	4c 8d 8e fc 00 00 00 	lea    r9,[rsi+0xfc]
   1807543b1:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807543b5:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807543b9:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   1807543c0:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807543c4:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807543c9:	48 8b cb             	mov    rcx,rbx
   1807543cc:	e8 ef 13 af ff       	call   0x1802457c0
   1807543d1:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807543d8:	00 
   1807543d9:	74 0e                	je     0x1807543e9
   1807543db:	33 d2                	xor    edx,edx
   1807543dd:	48 8b cb             	mov    rcx,rbx
   1807543e0:	e8 bb 96 15 02       	call   0x1828adaa0
   1807543e5:	84 c0                	test   al,al
   1807543e7:	74 35                	je     0x18075441e
   1807543e9:	48 8d 05 08 88 3d 02 	lea    rax,[rip+0x23d8808]        # 0x182b2cbf8
   1807543f0:	c7 45 f0 52 bf 33 69 	mov    DWORD PTR [rbp-0x10],0x6933bf52
   1807543f7:	4c 8d 8e 00 01 00 00 	lea    r9,[rsi+0x100]
   1807543fe:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   180754402:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180754406:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   18075440d:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   180754411:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180754416:	48 8b cb             	mov    rcx,rbx
   180754419:	e8 a2 13 af ff       	call   0x1802457c0
   18075441e:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180754425:	00 
   180754426:	74 0e                	je     0x180754436
   180754428:	33 d2                	xor    edx,edx
   18075442a:	48 8b cb             	mov    rcx,rbx
   18075442d:	e8 6e 96 15 02       	call   0x1828adaa0
   180754432:	84 c0                	test   al,al
   180754434:	74 35                	je     0x18075446b
   180754436:	48 8d 05 d3 87 3d 02 	lea    rax,[rip+0x23d87d3]        # 0x182b2cc10
   18075443d:	c7 45 f0 88 0e 7f 46 	mov    DWORD PTR [rbp-0x10],0x467f0e88
   180754444:	4c 8d 8e 04 01 00 00 	lea    r9,[rsi+0x104]
   18075444b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075444f:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180754453:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   18075445a:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   18075445e:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   180754463:	48 8b cb             	mov    rcx,rbx
   180754466:	e8 b5 22 af ff       	call   0x180246720
   18075446b:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180754472:	00 
   180754473:	74 0e                	je     0x180754483
   180754475:	33 d2                	xor    edx,edx
   180754477:	48 8b cb             	mov    rcx,rbx
   18075447a:	e8 21 96 15 02       	call   0x1828adaa0
   18075447f:	84 c0                	test   al,al
   180754481:	74 2f                	je     0x1807544b2
   180754483:	48 8d 05 9e 87 3d 02 	lea    rax,[rip+0x23d879e]        # 0x182b2cc28
   18075448a:	48 c7 45 f0 56 3d 34 	mov    QWORD PTR [rbp-0x10],0xffffffffa7343d56
   180754491:	a7 
   180754492:	4c 8d 8e 08 01 00 00 	lea    r9,[rsi+0x108]
   180754499:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   18075449d:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807544a1:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807544a6:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807544aa:	48 8b cb             	mov    rcx,rbx
   1807544ad:	e8 0e 13 af ff       	call   0x1802457c0
   1807544b2:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807544b9:	00 
   1807544ba:	74 0e                	je     0x1807544ca
   1807544bc:	33 d2                	xor    edx,edx
   1807544be:	48 8b cb             	mov    rcx,rbx
   1807544c1:	e8 da 95 15 02       	call   0x1828adaa0
   1807544c6:	84 c0                	test   al,al
   1807544c8:	74 35                	je     0x1807544ff
   1807544ca:	48 8d 05 6f 87 3d 02 	lea    rax,[rip+0x23d876f]        # 0x182b2cc40
   1807544d1:	c7 45 f0 8f 9f 86 51 	mov    DWORD PTR [rbp-0x10],0x51869f8f
   1807544d8:	4c 8d 8e 0c 01 00 00 	lea    r9,[rsi+0x10c]
   1807544df:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
   1807544e3:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1807544e7:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
   1807544ee:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
   1807544f2:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
   1807544f7:	48 8b cb             	mov    rcx,rbx
   1807544fa:	e8 81 11 af ff       	call   0x180245680
   1807544ff:	48 8b 9c 24 88 00 00 	mov    rbx,QWORD PTR [rsp+0x88]
   180754506:	00 
   180754507:	48 83 c4 50          	add    rsp,0x50
   18075450b:	5f                   	pop    rdi
   18075450c:	5e                   	pop    rsi
   18075450d:	5d                   	pop    rbp
   18075450e:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018075450f <.text+0x75350f>:
   18075450f:	48 8d 0d 6a 4c 50 03 	lea    rcx,[rip+0x3504c6a]        # 0x183c59180
   180754516:	e8 a1 8d 17 02       	call   0x1828cd2bc
   18075451b:	83 3d 5e 4c 50 03 ff 	cmp    DWORD PTR [rip+0x3504c5e],0xffffffff        # 0x183c59180
   180754522:	0f 85 03 eb ff ff    	jne    0x18075302b
   180754528:	e8 73 18 00 00       	call   0x180755da0
   18075452d:	48 8d 0d 4c 4c 50 03 	lea    rcx,[rip+0x3504c4c]        # 0x183c59180
   180754534:	48 89 05 3d 4c 50 03 	mov    QWORD PTR [rip+0x3504c3d],rax        # 0x183c59178
   18075453b:	e8 10 8d 17 02       	call   0x1828cd250
   180754540:	e9 e6 ea ff ff       	jmp    0x18075302b
