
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
   18075315c:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   180753163:	00 
   180753164:	4c 8b 74 24 70       	mov    r14,QWORD PTR [rsp+0x70]
   180753169:	74 0e                	je     0x180753179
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
   18075450f:	48 8d 0d 6a 4c 50 03 	lea    rcx,[rip+0x3504c6a]        # 0x183c59180
   180754516:	e8 a1 8d 17 02       	call   0x1828cd2bc
   18075451b:	83 3d 5e 4c 50 03 ff 	cmp    DWORD PTR [rip+0x3504c5e],0xffffffff        # 0x183c59180
   180754522:	0f 85 03 eb ff ff    	jne    0x18075302b
   180754528:	e8 73 18 00 00       	call   0x180755da0
   18075452d:	48 8d 0d 4c 4c 50 03 	lea    rcx,[rip+0x3504c4c]        # 0x183c59180
   180754534:	48 89 05 3d 4c 50 03 	mov    QWORD PTR [rip+0x3504c3d],rax        # 0x183c59178
   18075453b:	e8 10 8d 17 02       	call   0x1828cd250
   180754540:	e9 e6 ea ff ff       	jmp    0x18075302b
   180754545:	cc                   	int3
   180754546:	cc                   	int3
   180754547:	cc                   	int3
   180754548:	cc                   	int3
   180754549:	cc                   	int3
   18075454a:	cc                   	int3
   18075454b:	cc                   	int3
   18075454c:	cc                   	int3
   18075454d:	cc                   	int3
   18075454e:	cc                   	int3
   18075454f:	cc                   	int3
   180754550:	48 89 5c 24 20       	mov    QWORD PTR [rsp+0x20],rbx
   180754555:	55                   	push   rbp
   180754556:	56                   	push   rsi
   180754557:	57                   	push   rdi
   180754558:	41 56                	push   r14
   18075455a:	41 57                	push   r15
   18075455c:	48 8d ac 24 90 fe ff 	lea    rbp,[rsp-0x170]
   180754563:	ff 
   180754564:	48 81 ec 70 02 00 00 	sub    rsp,0x270
   18075456b:	48 8d 05 2e 50 15 03 	lea    rax,[rip+0x315502e]        # 0x1838a95a0
   180754572:	33 ff                	xor    edi,edi
   180754574:	4d 8b f0             	mov    r14,r8
   180754577:	48 8b da             	mov    rbx,rdx
   18075457a:	4c 8b f9             	mov    r15,rcx
   18075457d:	4c 3b c0             	cmp    r8,rax
   180754580:	75 3a                	jne    0x1807545bc
   180754582:	48 39 ba 40 01 00 00 	cmp    QWORD PTR [rdx+0x140],rdi
   180754589:	75 31                	jne    0x1807545bc
   18075458b:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   180754592:	00 00 
   180754594:	44 8b 05 65 76 e5 03 	mov    r8d,DWORD PTR [rip+0x3e57665]        # 0x1845abc00
   18075459b:	b9 48 4b 00 00       	mov    ecx,0x4b48
   1807545a0:	4a 8b 34 c0          	mov    rsi,QWORD PTR [rax+r8*8]
   1807545a4:	48 03 f1             	add    rsi,rcx
   1807545a7:	8b 06                	mov    eax,DWORD PTR [rsi]
   1807545a9:	39 05 81 5e 50 03    	cmp    DWORD PTR [rip+0x3505e81],eax        # 0x183c5a430
   1807545af:	0f 8f 0e 02 00 00    	jg     0x1807547c3
   1807545b5:	4c 8b 35 6c 5e 50 03 	mov    r14,QWORD PTR [rip+0x3505e6c]        # 0x183c5a428
   1807545bc:	4d 8b c6             	mov    r8,r14
   1807545bf:	48 8b d3             	mov    rdx,rbx
   1807545c2:	49 8b cf             	mov    rcx,r15
   1807545c5:	e8 86 4c 94 00       	call   0x181099250
   1807545ca:	48 8d b3 40 01 00 00 	lea    rsi,[rbx+0x140]
   1807545d1:	89 bd a8 01 00 00    	mov    DWORD PTR [rbp+0x1a8],edi
   1807545d7:	48 39 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],rdi
   1807545de:	74 19                	je     0x1807545f9
   1807545e0:	33 d2                	xor    edx,edx
   1807545e2:	48 8b cb             	mov    rcx,rbx
   1807545e5:	e8 b6 94 15 02       	call   0x1828adaa0
   1807545ea:	48 8d b3 40 01 00 00 	lea    rsi,[rbx+0x140]
   1807545f1:	84 c0                	test   al,al
   1807545f3:	0f 84 d4 00 00 00    	je     0x1807546cd
   1807545f9:	48 8b 83 28 01 00 00 	mov    rax,QWORD PTR [rbx+0x128]
   180754600:	4c 89 a4 24 a0 02 00 	mov    QWORD PTR [rsp+0x2a0],r12
   180754607:	00 
   180754608:	4c 8d 25 c1 6b 3d 02 	lea    r12,[rip+0x23d6bc1]        # 0x182b2b1d0
   18075460f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180754612:	c0 e9 02             	shr    cl,0x2
   180754615:	80 e1 0f             	and    cl,0xf
   180754618:	80 f9 01             	cmp    cl,0x1
   18075461b:	75 05                	jne    0x180754622
   18075461d:	48 8b c7             	mov    rax,rdi
   180754620:	eb 4b                	jmp    0x18075466d
   180754622:	80 f9 09             	cmp    cl,0x9
   180754625:	74 1c                	je     0x180754643
   180754627:	e8 44 d0 14 02       	call   0x1828a1670
   18075462c:	4c 8b c0             	mov    r8,rax
   18075462f:	48 8d 15 5a 47 27 02 	lea    rdx,[rip+0x227475a]        # 0x1829c8d90
   180754636:	48 8b cb             	mov    rcx,rbx
   180754639:	e8 32 d5 b5 ff       	call   0x1802b1b70
   18075463e:	48 8b c7             	mov    rax,rdi
   180754641:	eb 2a                	jmp    0x18075466d
   180754643:	45 33 c9             	xor    r9d,r9d
   180754646:	48 c7 44 24 20 8a 61 	mov    QWORD PTR [rsp+0x20],0xffffffffdb30618a
   18075464d:	30 db 
   18075464f:	4c 8d 85 a8 01 00 00 	lea    r8,[rbp+0x1a8]
   180754656:	4c 89 64 24 28       	mov    QWORD PTR [rsp+0x28],r12
   18075465b:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180754660:	48 8b c8             	mov    rcx,rax
   180754663:	e8 38 b5 14 02       	call   0x18289fba0
   180754668:	48 85 c0             	test   rax,rax
   18075466b:	75 35                	jne    0x1807546a2
   18075466d:	48 39 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],rdi
   180754674:	75 4f                	jne    0x1807546c5
   180754676:	48 8d b3 40 01 00 00 	lea    rsi,[rbx+0x140]
   18075467d:	48 85 c0             	test   rax,rax
   180754680:	75 20                	jne    0x1807546a2
   180754682:	45 33 c0             	xor    r8d,r8d
   180754685:	48 c7 44 24 20 8a 61 	mov    QWORD PTR [rsp+0x20],0xffffffffdb30618a
   18075468c:	30 db 
   18075468e:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180754693:	4c 89 64 24 28       	mov    QWORD PTR [rsp+0x28],r12
   180754698:	49 8b ce             	mov    rcx,r14
   18075469b:	e8 00 89 15 02       	call   0x1828acfa0
   1807546a0:	eb 23                	jmp    0x1807546c5
   1807546a2:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   1807546a7:	48 c7 44 24 20 8a 61 	mov    QWORD PTR [rsp+0x20],0xffffffffdb30618a
   1807546ae:	30 db 
   1807546b0:	48 8b cb             	mov    rcx,rbx
   1807546b3:	4c 89 64 24 28       	mov    QWORD PTR [rsp+0x28],r12
   1807546b8:	e8 73 91 15 02       	call   0x1828ad830
   1807546bd:	48 8b cb             	mov    rcx,rbx
   1807546c0:	e8 ab 8f 15 02       	call   0x1828ad670
   1807546c5:	4c 8b a4 24 a0 02 00 	mov    r12,QWORD PTR [rsp+0x2a0]
   1807546cc:	00 
   1807546cd:	48 39 3e             	cmp    QWORD PTR [rsi],rdi
   1807546d0:	74 12                	je     0x1807546e4
   1807546d2:	33 d2                	xor    edx,edx
   1807546d4:	48 8b cb             	mov    rcx,rbx
   1807546d7:	e8 c4 93 15 02       	call   0x1828adaa0
   1807546dc:	84 c0                	test   al,al
   1807546de:	0f 84 a2 00 00 00    	je     0x180754786
   1807546e4:	48 8b 83 28 01 00 00 	mov    rax,QWORD PTR [rbx+0x128]
   1807546eb:	4c 8d 3d ee 6a 3d 02 	lea    r15,[rip+0x23d6aee]        # 0x182b2b1e0
   1807546f2:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807546f5:	c0 e9 02             	shr    cl,0x2
   1807546f8:	80 e1 0f             	and    cl,0xf
   1807546fb:	80 f9 01             	cmp    cl,0x1
   1807546fe:	74 4b                	je     0x18075474b
   180754700:	80 f9 09             	cmp    cl,0x9
   180754703:	74 19                	je     0x18075471e
   180754705:	e8 66 cf 14 02       	call   0x1828a1670
   18075470a:	4c 8b c0             	mov    r8,rax
   18075470d:	48 8d 15 7c 46 27 02 	lea    rdx,[rip+0x227467c]        # 0x1829c8d90
   180754714:	48 8b cb             	mov    rcx,rbx
   180754717:	e8 54 d4 b5 ff       	call   0x1802b1b70
   18075471c:	eb 2d                	jmp    0x18075474b
   18075471e:	45 33 c9             	xor    r9d,r9d
   180754721:	48 c7 44 24 20 3c c8 	mov    QWORD PTR [rsp+0x20],0xffffffffdfecc83c
   180754728:	ec df 
   18075472a:	4c 8d 85 a8 01 00 00 	lea    r8,[rbp+0x1a8]
   180754731:	4c 89 7c 24 28       	mov    QWORD PTR [rsp+0x28],r15
   180754736:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   18075473b:	48 8b c8             	mov    rcx,rax
   18075473e:	e8 5d b4 14 02       	call   0x18289fba0
   180754743:	48 8b f8             	mov    rdi,rax
   180754746:	48 85 c0             	test   rax,rax
   180754749:	75 06                	jne    0x180754751
   18075474b:	48 83 3e 00          	cmp    QWORD PTR [rsi],0x0
   18075474f:	75 35                	jne    0x180754786
   180754751:	48 c7 44 24 20 3c c8 	mov    QWORD PTR [rsp+0x20],0xffffffffdfecc83c
   180754758:	ec df 
   18075475a:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   18075475f:	4c 89 7c 24 28       	mov    QWORD PTR [rsp+0x28],r15
   180754764:	48 85 ff             	test   rdi,rdi
   180754767:	75 0d                	jne    0x180754776
   180754769:	45 33 c0             	xor    r8d,r8d
   18075476c:	49 8b ce             	mov    rcx,r14
   18075476f:	e8 2c 88 15 02       	call   0x1828acfa0
   180754774:	eb 10                	jmp    0x180754786
   180754776:	48 8b cb             	mov    rcx,rbx
   180754779:	e8 b2 90 15 02       	call   0x1828ad830
   18075477e:	48 8b cb             	mov    rcx,rbx
   180754781:	e8 ea 8e 15 02       	call   0x1828ad670
   180754786:	48 8b 9c 24 b8 02 00 	mov    rbx,QWORD PTR [rsp+0x2b8]
   18075478d:	00 
   18075478e:	48 81 c4 70 02 00 00 	add    rsp,0x270
   180754795:	41 5f                	pop    r15
   180754797:	41 5e                	pop    r14
   180754799:	5f                   	pop    rdi
   18075479a:	5e                   	pop    rsi
   18075479b:	5d                   	pop    rbp
   18075479c:	c3                   	ret
   18075479d:	48 8d 4c 24 30       	lea    rcx,[rsp+0x30]
   1807547a2:	48 89 7d 58          	mov    QWORD PTR [rbp+0x58],rdi
   1807547a6:	e8 65 c5 af ff       	call   0x180250d10
   1807547ab:	48 8d 0d 7e 5c 50 03 	lea    rcx,[rip+0x3505c7e]        # 0x183c5a430
   1807547b2:	4c 89 35 6f 5c 50 03 	mov    QWORD PTR [rip+0x3505c6f],r14        # 0x183c5a428
   1807547b9:	e8 92 8a 17 02       	call   0x1828cd250
   1807547be:	e9 f2 fd ff ff       	jmp    0x1807545b5
   1807547c3:	48 8d 0d 66 5c 50 03 	lea    rcx,[rip+0x3505c66]        # 0x183c5a430
   1807547ca:	e8 ed 8a 17 02       	call   0x1828cd2bc
   1807547cf:	83 3d 5a 5c 50 03 ff 	cmp    DWORD PTR [rip+0x3505c5a],0xffffffff        # 0x183c5a430
   1807547d6:	0f 85 d9 fd ff ff    	jne    0x1807545b5
   1807547dc:	48 8d 8d 80 00 00 00 	lea    rcx,[rbp+0x80]
   1807547e3:	e8 28 fb fd ff       	call   0x180734310
   1807547e8:	8b 0e                	mov    ecx,DWORD PTR [rsi]
   1807547ea:	4c 8b f0             	mov    r14,rax
   1807547ed:	39 0d fd 5b 50 03    	cmp    DWORD PTR [rip+0x3505bfd],ecx        # 0x183c5a3f0
   1807547f3:	48 89 85 b0 01 00 00 	mov    QWORD PTR [rbp+0x1b0],rax
   1807547fa:	7e 3b                	jle    0x180754837
   1807547fc:	48 8d 0d ed 5b 50 03 	lea    rcx,[rip+0x3505bed]        # 0x183c5a3f0
   180754803:	e8 b4 8a 17 02       	call   0x1828cd2bc
   180754808:	83 3d e1 5b 50 03 ff 	cmp    DWORD PTR [rip+0x3505be1],0xffffffff        # 0x183c5a3f0
   18075480f:	75 26                	jne    0x180754837
   180754811:	33 d2                	xor    edx,edx
   180754813:	48 8d 0d d6 49 50 03 	lea    rcx,[rip+0x35049d6]        # 0x183c591f0
   18075481a:	e8 91 69 14 02       	call   0x18289b1b0
   18075481f:	48 8d 0d 7a fc 1d 02 	lea    rcx,[rip+0x21dfc7a]        # 0x1829344a0
   180754826:	e8 8d 8e 17 02       	call   0x1828cd6b8
   18075482b:	48 8d 0d be 5b 50 03 	lea    rcx,[rip+0x3505bbe]        # 0x183c5a3f0
   180754832:	e8 19 8a 17 02       	call   0x1828cd250
   180754837:	33 d2                	xor    edx,edx
   180754839:	48 8d 4c 24 30       	lea    rcx,[rsp+0x30]
   18075483e:	e8 9d 7b 15 02       	call   0x1828ac3e0
   180754843:	48 8d 0d a6 49 50 03 	lea    rcx,[rip+0x35049a6]        # 0x183c591f0
   18075484a:	e8 81 49 15 02       	call   0x1828a91d0
   18075484f:	4c 8b c0             	mov    r8,rax
   180754852:	48 8d 95 b0 01 00 00 	lea    rdx,[rbp+0x1b0]
   180754859:	48 8d 4c 24 30       	lea    rcx,[rsp+0x30]
   18075485e:	e8 ad cb fd ff       	call   0x180731410
   180754863:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180754866:	33 d2                	xor    edx,edx
   180754868:	49 8b ce             	mov    rcx,r14
   18075486b:	ff 50 20             	call   QWORD PTR [rax+0x20]
   18075486e:	8b 06                	mov    eax,DWORD PTR [rsi]
   180754870:	39 05 92 5b 50 03    	cmp    DWORD PTR [rip+0x3505b92],eax        # 0x183c5a408
   180754876:	7e 3e                	jle    0x1807548b6
   180754878:	48 8d 0d 89 5b 50 03 	lea    rcx,[rip+0x3505b89]        # 0x183c5a408
   18075487f:	e8 38 8a 17 02       	call   0x1828cd2bc
   180754884:	83 3d 7d 5b 50 03 ff 	cmp    DWORD PTR [rip+0x3505b7d],0xffffffff        # 0x183c5a408
   18075488b:	75 29                	jne    0x1807548b6
   18075488d:	41 b0 08             	mov    r8b,0x8
   180754890:	48 8d 0d 61 5b 50 03 	lea    rcx,[rip+0x3505b61]        # 0x183c5a3f8
   180754897:	b2 01                	mov    dl,0x1
   180754899:	e8 c2 6e 14 02       	call   0x18289b760
   18075489e:	48 8d 0d 3b fd 1d 02 	lea    rcx,[rip+0x21dfd3b]        # 0x1829345e0
   1807548a5:	e8 0e 8e 17 02       	call   0x1828cd6b8
   1807548aa:	48 8d 0d 57 5b 50 03 	lea    rcx,[rip+0x3505b57]        # 0x183c5a408
   1807548b1:	e8 9a 89 17 02       	call   0x1828cd250
   1807548b6:	8b 06                	mov    eax,DWORD PTR [rsi]
   1807548b8:	4c 8d 35 51 5b 50 03 	lea    r14,[rip+0x3505b51]        # 0x183c5a410
   1807548bf:	39 05 5b 5b 50 03    	cmp    DWORD PTR [rip+0x3505b5b],eax        # 0x183c5a420
   1807548c5:	7e 3f                	jle    0x180754906
   1807548c7:	48 8d 0d 52 5b 50 03 	lea    rcx,[rip+0x3505b52]        # 0x183c5a420
   1807548ce:	e8 e9 89 17 02       	call   0x1828cd2bc
   1807548d3:	83 3d 46 5b 50 03 ff 	cmp    DWORD PTR [rip+0x3505b46],0xffffffff        # 0x183c5a420
   1807548da:	75 2a                	jne    0x180754906
   1807548dc:	48 8d 0d 0d 49 50 03 	lea    rcx,[rip+0x350490d]        # 0x183c591f0
   1807548e3:	e8 e8 48 15 02       	call   0x1828a91d0
   1807548e8:	48 8b d0             	mov    rdx,rax
   1807548eb:	4c 8d 05 06 5b 50 03 	lea    r8,[rip+0x3505b06]        # 0x183c5a3f8
   1807548f2:	49 8b ce             	mov    rcx,r14
   1807548f5:	e8 d6 76 15 02       	call   0x1828abfd0
   1807548fa:	48 8d 0d 1f 5b 50 03 	lea    rcx,[rip+0x3505b1f]        # 0x183c5a420
   180754901:	e8 4a 89 17 02       	call   0x1828cd250
   180754906:	8b 45 5c             	mov    eax,DWORD PTR [rbp+0x5c]
   180754909:	89 7d 58             	mov    DWORD PTR [rbp+0x58],edi
   18075490c:	a9 ff ff ff 7f       	test   eax,0x7fffffff
   180754911:	0f 86 86 fe ff ff    	jbe    0x18075479d
   180754917:	c1 e8 1f             	shr    eax,0x1f
   18075491a:	84 c0                	test   al,al
   18075491c:	75 14                	jne    0x180754932
   18075491e:	48 8b 05 f3 eb 24 02 	mov    rax,QWORD PTR [rip+0x224ebf3]        # 0x1829a3518
   180754925:	48 8b 55 60          	mov    rdx,QWORD PTR [rbp+0x60]
   180754929:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18075492c:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18075492f:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180754932:	48 89 7d 60          	mov    QWORD PTR [rbp+0x60],rdi
   180754936:	e9 62 fe ff ff       	jmp    0x18075479d
   18075493b:	cc                   	int3
   18075493c:	cc                   	int3
   18075493d:	cc                   	int3
   18075493e:	cc                   	int3
   18075493f:	cc                   	int3
   180754940:	48 8d 05 e1 83 3d 02 	lea    rax,[rip+0x23d83e1]        # 0x182b2cd28
   180754947:	c3                   	ret
   180754948:	cc                   	int3
   180754949:	cc                   	int3
   18075494a:	cc                   	int3
   18075494b:	cc                   	int3
   18075494c:	cc                   	int3
   18075494d:	cc                   	int3
   18075494e:	cc                   	int3
   18075494f:	cc                   	int3
   180754950:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   180754955:	57                   	push   rdi
   180754956:	48 83 ec 30          	sub    rsp,0x30
   18075495a:	48 89 74 24 40       	mov    QWORD PTR [rsp+0x40],rsi
   18075495f:	48 8b da             	mov    rbx,rdx
   180754962:	e8 29 7c 94 00       	call   0x18109c590
   180754967:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   18075496e:	00 
   18075496f:	74 17                	je     0x180754988
   180754971:	33 d2                	xor    edx,edx
   180754973:	48 8b cb             	mov    rcx,rbx
   180754976:	e8 55 91 15 02       	call   0x1828adad0
   18075497b:	84 c0                	test   al,al
   18075497d:	74 77                	je     0x1807549f6
   18075497f:	80 bb 48 01 00 00 00 	cmp    BYTE PTR [rbx+0x148],0x0
   180754986:	74 6e                	je     0x1807549f6
   180754988:	48 8b 8b 20 01 00 00 	mov    rcx,QWORD PTR [rbx+0x120]
   18075498f:	48 8d 35 3a 68 3d 02 	lea    rsi,[rip+0x23d683a]        # 0x182b2b1d0
   180754996:	45 33 c9             	xor    r9d,r9d
   180754999:	48 89 74 24 28       	mov    QWORD PTR [rsp+0x28],rsi
   18075499e:	4c 8d 44 24 48       	lea    r8,[rsp+0x48]
   1807549a3:	c7 44 24 48 ff ff ff 	mov    DWORD PTR [rsp+0x48],0xffffffff
   1807549aa:	ff 
   1807549ab:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   1807549b0:	48 c7 44 24 20 8a 61 	mov    QWORD PTR [rsp+0x20],0xffffffffdb30618a
   1807549b7:	30 db 
   1807549b9:	e8 e2 b1 14 02       	call   0x18289fba0
   1807549be:	48 85 c0             	test   rax,rax
   1807549c1:	74 14                	je     0x1807549d7
   1807549c3:	4c 8b c6             	mov    r8,rsi
   1807549c6:	48 8d 15 a3 43 27 02 	lea    rdx,[rip+0x22743a3]        # 0x1829c8d70
   1807549cd:	48 8b cb             	mov    rcx,rbx
   1807549d0:	e8 9b d1 b5 ff       	call   0x1802b1b70
   1807549d5:	eb 1f                	jmp    0x1807549f6
   1807549d7:	48 8b 8b 20 01 00 00 	mov    rcx,QWORD PTR [rbx+0x120]
   1807549de:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   1807549e3:	48 c7 44 24 20 8a 61 	mov    QWORD PTR [rsp+0x20],0xffffffffdb30618a
   1807549ea:	30 db 
   1807549ec:	48 89 74 24 28       	mov    QWORD PTR [rsp+0x28],rsi
   1807549f1:	e8 ba 5e 15 02       	call   0x1828aa8b0
   1807549f6:	48 83 bb 40 01 00 00 	cmp    QWORD PTR [rbx+0x140],0x0
   1807549fd:	00 
   1807549fe:	48 8b 74 24 40       	mov    rsi,QWORD PTR [rsp+0x40]
   180754a03:	74 17                	je     0x180754a1c
   180754a05:	33 d2                	xor    edx,edx
   180754a07:	48 8b cb             	mov    rcx,rbx
   180754a0a:	e8 c1 90 15 02       	call   0x1828adad0
   180754a0f:	84 c0                	test   al,al
   180754a11:	74 7f                	je     0x180754a92
   180754a13:	80 bb 48 01 00 00 00 	cmp    BYTE PTR [rbx+0x148],0x0
   180754a1a:	74 76                	je     0x180754a92
   180754a1c:	48 8b 8b 20 01 00 00 	mov    rcx,QWORD PTR [rbx+0x120]
   180754a23:	48 8d 3d b6 67 3d 02 	lea    rdi,[rip+0x23d67b6]        # 0x182b2b1e0
   180754a2a:	45 33 c9             	xor    r9d,r9d
   180754a2d:	48 89 7c 24 28       	mov    QWORD PTR [rsp+0x28],rdi
   180754a32:	4c 8d 44 24 48       	lea    r8,[rsp+0x48]
   180754a37:	c7 44 24 48 ff ff ff 	mov    DWORD PTR [rsp+0x48],0xffffffff
   180754a3e:	ff 
   180754a3f:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180754a44:	48 c7 44 24 20 3c c8 	mov    QWORD PTR [rsp+0x20],0xffffffffdfecc83c
   180754a4b:	ec df 
   180754a4d:	e8 4e b1 14 02       	call   0x18289fba0
   180754a52:	48 85 c0             	test   rax,rax
   180754a55:	74 1c                	je     0x180754a73
   180754a57:	4c 8b c7             	mov    r8,rdi
   180754a5a:	48 8d 15 0f 43 27 02 	lea    rdx,[rip+0x227430f]        # 0x1829c8d70
   180754a61:	48 8b cb             	mov    rcx,rbx
   180754a64:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]
   180754a69:	48 83 c4 30          	add    rsp,0x30
   180754a6d:	5f                   	pop    rdi
   180754a6e:	e9 fd d0 b5 ff       	jmp    0x1802b1b70
   180754a73:	48 8b 8b 20 01 00 00 	mov    rcx,QWORD PTR [rbx+0x120]
   180754a7a:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   180754a7f:	48 c7 44 24 20 3c c8 	mov    QWORD PTR [rsp+0x20],0xffffffffdfecc83c
   180754a86:	ec df 
   180754a88:	48 89 7c 24 28       	mov    QWORD PTR [rsp+0x28],rdi
   180754a8d:	e8 1e 5e 15 02       	call   0x1828aa8b0
   180754a92:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]
   180754a97:	48 83 c4 30          	add    rsp,0x30
   180754a9b:	5f                   	pop    rdi
   180754a9c:	c3                   	ret
   180754a9d:	cc                   	int3
   180754a9e:	cc                   	int3
   180754a9f:	cc                   	int3
   180754aa0:	c2 00 00             	ret    0x0
   180754aa3:	cc                   	int3
   180754aa4:	cc                   	int3
   180754aa5:	cc                   	int3
   180754aa6:	cc                   	int3
   180754aa7:	cc                   	int3
   180754aa8:	cc                   	int3
   180754aa9:	cc                   	int3
   180754aaa:	cc                   	int3
   180754aab:	cc                   	int3
   180754aac:	cc                   	int3
   180754aad:	cc                   	int3
   180754aae:	cc                   	int3
   180754aaf:	cc                   	int3
   180754ab0:	40 55                	rex push rbp
   180754ab2:	56                   	push   rsi
   180754ab3:	57                   	push   rdi
   180754ab4:	48 8b ec             	mov    rbp,rsp
   180754ab7:	48 81 ec 80 00 00 00 	sub    rsp,0x80
   180754abe:	48 83 ba 40 01 00 00 	cmp    QWORD PTR [rdx+0x140],0x0
   180754ac5:	00 
   180754ac6:	48 8b fa             	mov    rdi,rdx
   180754ac9:	48 8b f1             	mov    rsi,rcx
   180754acc:	74 12                	je     0x180754ae0
   180754ace:	33 d2                	xor    edx,edx
   180754ad0:	48 8b cf             	mov    rcx,rdi
   180754ad3:	e8 f8 8f 15 02       	call   0x1828adad0
   180754ad8:	84 c0                	test   al,al
   180754ada:	0f 84 78 01 00 00    	je     0x180754c58
   180754ae0:	48 8b 8f 20 01 00 00 	mov    rcx,QWORD PTR [rdi+0x120]
   180754ae7:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   180754aeb:	48 89 9c 24 a0 00 00 	mov    QWORD PTR [rsp+0xa0],rbx
   180754af2:	00 
   180754af3:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
   180754af7:	48 8d 1d 4a 7a 3d 02 	lea    rbx,[rip+0x23d7a4a]        # 0x182b2c548
   180754afe:	4c 89 74 24 78       	mov    QWORD PTR [rsp+0x78],r14
   180754b03:	45 33 c9             	xor    r9d,r9d
   180754b06:	48 89 5d d8          	mov    QWORD PTR [rbp-0x28],rbx
   180754b0a:	4c 89 7c 24 70       	mov    QWORD PTR [rsp+0x70],r15
   180754b0f:	c7 45 28 ff ff ff ff 	mov    DWORD PTR [rbp+0x28],0xffffffff
   180754b16:	c7 45 d0 60 26 43 0b 	mov    DWORD PTR [rbp-0x30],0xb432660
   180754b1d:	c7 45 d4 ff ff ff ff 	mov    DWORD PTR [rbp-0x2c],0xffffffff
   180754b24:	e8 77 b0 14 02       	call   0x18289fba0
   180754b29:	4c 8b f0             	mov    r14,rax
   180754b2c:	48 85 c0             	test   rax,rax
   180754b2f:	74 14                	je     0x180754b45
   180754b31:	4c 8b c3             	mov    r8,rbx
   180754b34:	48 8d 15 35 42 27 02 	lea    rdx,[rip+0x2274235]        # 0x1829c8d70
   180754b3b:	48 8b cf             	mov    rcx,rdi
   180754b3e:	e8 2d d0 b5 ff       	call   0x1802b1b70
   180754b43:	eb 25                	jmp    0x180754b6a
   180754b45:	48 8b 8f 20 01 00 00 	mov    rcx,QWORD PTR [rdi+0x120]
   180754b4c:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754b50:	c7 45 e0 60 26 43 0b 	mov    DWORD PTR [rbp-0x20],0xb432660
   180754b57:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754b5e:	48 89 5d e8          	mov    QWORD PTR [rbp-0x18],rbx
   180754b62:	e8 49 5d 15 02       	call   0x1828aa8b0
   180754b67:	4c 8b f0             	mov    r14,rax
   180754b6a:	48 63 1e             	movsxd rbx,DWORD PTR [rsi]
   180754b6d:	48 8d 4d 30          	lea    rcx,[rbp+0x30]
   180754b71:	45 33 ff             	xor    r15d,r15d
   180754b74:	c7 45 c4 08 00 00 c0 	mov    DWORD PTR [rbp-0x3c],0xc0000008
   180754b7b:	44 89 7d c0          	mov    DWORD PTR [rbp-0x40],r15d
   180754b7f:	4c 89 7d c8          	mov    QWORD PTR [rbp-0x38],r15
   180754b83:	e8 78 1c 30 01       	call   0x181a56800
   180754b88:	48 8b 4d 30          	mov    rcx,QWORD PTR [rbp+0x30]
   180754b8c:	48 8d 55 38          	lea    rdx,[rbp+0x38]
   180754b90:	4c 8b c3             	mov    r8,rbx
   180754b93:	e8 38 2e 11 02       	call   0x1828679d0
   180754b98:	48 8b 4d 38          	mov    rcx,QWORD PTR [rbp+0x38]
   180754b9c:	48 85 c9             	test   rcx,rcx
   180754b9f:	74 73                	je     0x180754c14
   180754ba1:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
   180754ba4:	4c 8b 01             	mov    r8,QWORD PTR [rcx]
   180754ba7:	a9 ff ff ff 3f       	test   eax,0x3fffffff
   180754bac:	76 10                	jbe    0x180754bbe
   180754bae:	0f ba e0 1e          	bt     eax,0x1e
   180754bb2:	48 8d 45 c8          	lea    rax,[rbp-0x38]
   180754bb6:	48 0f 43 45 c8       	cmovae rax,QWORD PTR [rbp-0x38]
   180754bbb:	44 88 38             	mov    BYTE PTR [rax],r15b
   180754bbe:	81 65 c0 00 00 00 c0 	and    DWORD PTR [rbp-0x40],0xc0000000
   180754bc5:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
   180754bc9:	33 d2                	xor    edx,edx
   180754bcb:	44 88 7c 24 20       	mov    BYTE PTR [rsp+0x20],r15b
   180754bd0:	41 b9 ff ff ff ff    	mov    r9d,0xffffffff
   180754bd6:	ff 15 bc e7 24 02    	call   QWORD PTR [rip+0x224e7bc]        # 0x1829a3398
   180754bdc:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
   180754bdf:	0f ba e0 1e          	bt     eax,0x1e
   180754be3:	73 11                	jae    0x180754bf6
   180754be5:	48 8d 55 c8          	lea    rdx,[rbp-0x38]
   180754be9:	41 b0 1a             	mov    r8b,0x1a
   180754bec:	49 8b ce             	mov    rcx,r14
   180754bef:	e8 4c 71 15 02       	call   0x1828abd40
   180754bf4:	eb 44                	jmp    0x180754c3a
   180754bf6:	a9 ff ff ff 3f       	test   eax,0x3fffffff
   180754bfb:	48 8d 15 a4 c3 26 02 	lea    rdx,[rip+0x226c3a4]        # 0x1829c0fa6
   180754c02:	41 b0 1a             	mov    r8b,0x1a
   180754c05:	49 8b ce             	mov    rcx,r14
   180754c08:	48 0f 47 55 c8       	cmova  rdx,QWORD PTR [rbp-0x38]
   180754c0d:	e8 2e 71 15 02       	call   0x1828abd40
   180754c12:	eb 26                	jmp    0x180754c3a
   180754c14:	48 63 1e             	movsxd rbx,DWORD PTR [rsi]
   180754c17:	45 33 c9             	xor    r9d,r9d
   180754c1a:	44 88 7c 24 30       	mov    BYTE PTR [rsp+0x30],r15b
   180754c1f:	41 b0 14             	mov    r8b,0x14
   180754c22:	44 89 7c 24 28       	mov    DWORD PTR [rsp+0x28],r15d
   180754c27:	b2 03                	mov    dl,0x3
   180754c29:	49 8b ce             	mov    rcx,r14
   180754c2c:	4c 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],r15
   180754c31:	e8 ea 0e 15 02       	call   0x1828a5b20
   180754c36:	49 89 5e 08          	mov    QWORD PTR [r14+0x8],rbx
   180754c3a:	33 d2                	xor    edx,edx
   180754c3c:	48 8d 4d c0          	lea    rcx,[rbp-0x40]
   180754c40:	ff 15 42 e7 24 02    	call   QWORD PTR [rip+0x224e742]        # 0x1829a3388
   180754c46:	4c 8b 7c 24 70       	mov    r15,QWORD PTR [rsp+0x70]
   180754c4b:	4c 8b 74 24 78       	mov    r14,QWORD PTR [rsp+0x78]
   180754c50:	48 8b 9c 24 a0 00 00 	mov    rbx,QWORD PTR [rsp+0xa0]
   180754c57:	00 
   180754c58:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754c5f:	00 
   180754c60:	74 0e                	je     0x180754c70
   180754c62:	33 d2                	xor    edx,edx
   180754c64:	48 8b cf             	mov    rcx,rdi
   180754c67:	e8 64 8e 15 02       	call   0x1828adad0
   180754c6c:	84 c0                	test   al,al
   180754c6e:	74 29                	je     0x180754c99
   180754c70:	48 8d 05 e1 78 3d 02 	lea    rax,[rip+0x23d78e1]        # 0x182b2c558
   180754c77:	c7 45 e0 76 f9 df 50 	mov    DWORD PTR [rbp-0x20],0x50dff976
   180754c7e:	4c 8d 46 04          	lea    r8,[rsi+0x4]
   180754c82:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754c86:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754c8a:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754c91:	48 8b cf             	mov    rcx,rdi
   180754c94:	e8 d7 3d af ff       	call   0x180248a70
   180754c99:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754ca0:	00 
   180754ca1:	74 0e                	je     0x180754cb1
   180754ca3:	33 d2                	xor    edx,edx
   180754ca5:	48 8b cf             	mov    rcx,rdi
   180754ca8:	e8 23 8e 15 02       	call   0x1828adad0
   180754cad:	84 c0                	test   al,al
   180754caf:	74 29                	je     0x180754cda
   180754cb1:	48 8d 05 b8 78 3d 02 	lea    rax,[rip+0x23d78b8]        # 0x182b2c570
   180754cb8:	c7 45 e0 f4 a9 36 01 	mov    DWORD PTR [rbp-0x20],0x136a9f4
   180754cbf:	4c 8d 46 08          	lea    r8,[rsi+0x8]
   180754cc3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754cc7:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754ccb:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754cd2:	48 8b cf             	mov    rcx,rdi
   180754cd5:	e8 96 3d af ff       	call   0x180248a70
   180754cda:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754ce1:	00 
   180754ce2:	74 0e                	je     0x180754cf2
   180754ce4:	33 d2                	xor    edx,edx
   180754ce6:	48 8b cf             	mov    rcx,rdi
   180754ce9:	e8 e2 8d 15 02       	call   0x1828adad0
   180754cee:	84 c0                	test   al,al
   180754cf0:	74 23                	je     0x180754d15
   180754cf2:	48 8d 05 97 78 3d 02 	lea    rax,[rip+0x23d7897]        # 0x182b2c590
   180754cf9:	48 c7 45 e0 00 45 7d 	mov    QWORD PTR [rbp-0x20],0xffffffffaf7d4500
   180754d00:	af 
   180754d01:	4c 8d 46 0c          	lea    r8,[rsi+0xc]
   180754d05:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754d09:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754d0d:	48 8b cf             	mov    rcx,rdi
   180754d10:	e8 5b 3d af ff       	call   0x180248a70
   180754d15:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754d1c:	00 
   180754d1d:	74 0e                	je     0x180754d2d
   180754d1f:	33 d2                	xor    edx,edx
   180754d21:	48 8b cf             	mov    rcx,rdi
   180754d24:	e8 a7 8d 15 02       	call   0x1828adad0
   180754d29:	84 c0                	test   al,al
   180754d2b:	74 23                	je     0x180754d50
   180754d2d:	48 8d 05 7c 78 3d 02 	lea    rax,[rip+0x23d787c]        # 0x182b2c5b0
   180754d34:	48 c7 45 e0 6e 84 40 	mov    QWORD PTR [rbp-0x20],0xffffffffeb40846e
   180754d3b:	eb 
   180754d3c:	4c 8d 46 10          	lea    r8,[rsi+0x10]
   180754d40:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754d44:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754d48:	48 8b cf             	mov    rcx,rdi
   180754d4b:	e8 60 47 af ff       	call   0x1802494b0
   180754d50:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754d57:	00 
   180754d58:	74 0e                	je     0x180754d68
   180754d5a:	33 d2                	xor    edx,edx
   180754d5c:	48 8b cf             	mov    rcx,rdi
   180754d5f:	e8 6c 8d 15 02       	call   0x1828adad0
   180754d64:	84 c0                	test   al,al
   180754d66:	74 29                	je     0x180754d91
   180754d68:	48 8d 05 61 78 3d 02 	lea    rax,[rip+0x23d7861]        # 0x182b2c5d0
   180754d6f:	c7 45 e0 7a 01 1a 5f 	mov    DWORD PTR [rbp-0x20],0x5f1a017a
   180754d76:	4c 8d 46 14          	lea    r8,[rsi+0x14]
   180754d7a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754d7e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754d82:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754d89:	48 8b cf             	mov    rcx,rdi
   180754d8c:	e8 df 3c af ff       	call   0x180248a70
   180754d91:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754d98:	00 
   180754d99:	74 0e                	je     0x180754da9
   180754d9b:	33 d2                	xor    edx,edx
   180754d9d:	48 8b cf             	mov    rcx,rdi
   180754da0:	e8 2b 8d 15 02       	call   0x1828adad0
   180754da5:	84 c0                	test   al,al
   180754da7:	74 29                	je     0x180754dd2
   180754da9:	48 8d 05 40 78 3d 02 	lea    rax,[rip+0x23d7840]        # 0x182b2c5f0
   180754db0:	c7 45 e0 22 5d 7b 27 	mov    DWORD PTR [rbp-0x20],0x277b5d22
   180754db7:	4c 8d 46 18          	lea    r8,[rsi+0x18]
   180754dbb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754dbf:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754dc3:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754dca:	48 8b cf             	mov    rcx,rdi
   180754dcd:	e8 9e 3c af ff       	call   0x180248a70
   180754dd2:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754dd9:	00 
   180754dda:	74 0e                	je     0x180754dea
   180754ddc:	33 d2                	xor    edx,edx
   180754dde:	48 8b cf             	mov    rcx,rdi
   180754de1:	e8 ea 8c 15 02       	call   0x1828adad0
   180754de6:	84 c0                	test   al,al
   180754de8:	74 23                	je     0x180754e0d
   180754dea:	48 8d 05 1f 78 3d 02 	lea    rax,[rip+0x23d781f]        # 0x182b2c610
   180754df1:	48 c7 45 e0 b5 94 93 	mov    QWORD PTR [rbp-0x20],0xffffffffeb9394b5
   180754df8:	eb 
   180754df9:	4c 8d 46 1c          	lea    r8,[rsi+0x1c]
   180754dfd:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754e01:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754e05:	48 8b cf             	mov    rcx,rdi
   180754e08:	e8 63 3c af ff       	call   0x180248a70
   180754e0d:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754e14:	00 
   180754e15:	74 0e                	je     0x180754e25
   180754e17:	33 d2                	xor    edx,edx
   180754e19:	48 8b cf             	mov    rcx,rdi
   180754e1c:	e8 af 8c 15 02       	call   0x1828adad0
   180754e21:	84 c0                	test   al,al
   180754e23:	74 29                	je     0x180754e4e
   180754e25:	48 8d 05 04 78 3d 02 	lea    rax,[rip+0x23d7804]        # 0x182b2c630
   180754e2c:	c7 45 e0 47 42 56 51 	mov    DWORD PTR [rbp-0x20],0x51564247
   180754e33:	4c 8d 46 20          	lea    r8,[rsi+0x20]
   180754e37:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754e3b:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754e3f:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754e46:	48 8b cf             	mov    rcx,rdi
   180754e49:	e8 22 3c af ff       	call   0x180248a70
   180754e4e:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754e55:	00 
   180754e56:	74 0e                	je     0x180754e66
   180754e58:	33 d2                	xor    edx,edx
   180754e5a:	48 8b cf             	mov    rcx,rdi
   180754e5d:	e8 6e 8c 15 02       	call   0x1828adad0
   180754e62:	84 c0                	test   al,al
   180754e64:	74 23                	je     0x180754e89
   180754e66:	48 8d 05 e3 77 3d 02 	lea    rax,[rip+0x23d77e3]        # 0x182b2c650
   180754e6d:	48 c7 45 e0 26 dd af 	mov    QWORD PTR [rbp-0x20],0xffffffffb4afdd26
   180754e74:	b4 
   180754e75:	4c 8d 46 24          	lea    r8,[rsi+0x24]
   180754e79:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754e7d:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754e81:	48 8b cf             	mov    rcx,rdi
   180754e84:	e8 e7 3b af ff       	call   0x180248a70
   180754e89:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754e90:	00 
   180754e91:	74 0e                	je     0x180754ea1
   180754e93:	33 d2                	xor    edx,edx
   180754e95:	48 8b cf             	mov    rcx,rdi
   180754e98:	e8 33 8c 15 02       	call   0x1828adad0
   180754e9d:	84 c0                	test   al,al
   180754e9f:	74 29                	je     0x180754eca
   180754ea1:	48 8d 05 c8 77 3d 02 	lea    rax,[rip+0x23d77c8]        # 0x182b2c670
   180754ea8:	c7 45 e0 0b 03 9e 65 	mov    DWORD PTR [rbp-0x20],0x659e030b
   180754eaf:	4c 8d 46 28          	lea    r8,[rsi+0x28]
   180754eb3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754eb7:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754ebb:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754ec2:	48 8b cf             	mov    rcx,rdi
   180754ec5:	e8 a6 3b af ff       	call   0x180248a70
   180754eca:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754ed1:	00 
   180754ed2:	74 0e                	je     0x180754ee2
   180754ed4:	33 d2                	xor    edx,edx
   180754ed6:	48 8b cf             	mov    rcx,rdi
   180754ed9:	e8 f2 8b 15 02       	call   0x1828adad0
   180754ede:	84 c0                	test   al,al
   180754ee0:	74 29                	je     0x180754f0b
   180754ee2:	48 8d 05 97 77 3d 02 	lea    rax,[rip+0x23d7797]        # 0x182b2c680
   180754ee9:	c7 45 e0 71 ca 2a 5c 	mov    DWORD PTR [rbp-0x20],0x5c2aca71
   180754ef0:	4c 8d 46 2c          	lea    r8,[rsi+0x2c]
   180754ef4:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754ef8:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754efc:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754f03:	48 8b cf             	mov    rcx,rdi
   180754f06:	e8 65 3b af ff       	call   0x180248a70
   180754f0b:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754f12:	00 
   180754f13:	74 0e                	je     0x180754f23
   180754f15:	33 d2                	xor    edx,edx
   180754f17:	48 8b cf             	mov    rcx,rdi
   180754f1a:	e8 b1 8b 15 02       	call   0x1828adad0
   180754f1f:	84 c0                	test   al,al
   180754f21:	74 23                	je     0x180754f46
   180754f23:	48 8d 05 6e 77 3d 02 	lea    rax,[rip+0x23d776e]        # 0x182b2c698
   180754f2a:	48 c7 45 e0 2c ce ea 	mov    QWORD PTR [rbp-0x20],0xffffffffaceace2c
   180754f31:	ac 
   180754f32:	4c 8d 46 30          	lea    r8,[rsi+0x30]
   180754f36:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754f3a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754f3e:	48 8b cf             	mov    rcx,rdi
   180754f41:	e8 2a 3b af ff       	call   0x180248a70
   180754f46:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754f4d:	00 
   180754f4e:	74 0e                	je     0x180754f5e
   180754f50:	33 d2                	xor    edx,edx
   180754f52:	48 8b cf             	mov    rcx,rdi
   180754f55:	e8 76 8b 15 02       	call   0x1828adad0
   180754f5a:	84 c0                	test   al,al
   180754f5c:	74 29                	je     0x180754f87
   180754f5e:	48 8d 05 4b 77 3d 02 	lea    rax,[rip+0x23d774b]        # 0x182b2c6b0
   180754f65:	c7 45 e0 19 41 1e 7a 	mov    DWORD PTR [rbp-0x20],0x7a1e4119
   180754f6c:	4c 8d 46 34          	lea    r8,[rsi+0x34]
   180754f70:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754f74:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754f78:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754f7f:	48 8b cf             	mov    rcx,rdi
   180754f82:	e8 e9 3a af ff       	call   0x180248a70
   180754f87:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754f8e:	00 
   180754f8f:	74 0e                	je     0x180754f9f
   180754f91:	33 d2                	xor    edx,edx
   180754f93:	48 8b cf             	mov    rcx,rdi
   180754f96:	e8 35 8b 15 02       	call   0x1828adad0
   180754f9b:	84 c0                	test   al,al
   180754f9d:	74 29                	je     0x180754fc8
   180754f9f:	48 8d 05 32 77 3d 02 	lea    rax,[rip+0x23d7732]        # 0x182b2c6d8
   180754fa6:	c7 45 e0 6c 9f eb 42 	mov    DWORD PTR [rbp-0x20],0x42eb9f6c
   180754fad:	4c 8d 46 38          	lea    r8,[rsi+0x38]
   180754fb1:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754fb5:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754fb9:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180754fc0:	48 8b cf             	mov    rcx,rdi
   180754fc3:	e8 a8 3a af ff       	call   0x180248a70
   180754fc8:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180754fcf:	00 
   180754fd0:	74 0e                	je     0x180754fe0
   180754fd2:	33 d2                	xor    edx,edx
   180754fd4:	48 8b cf             	mov    rcx,rdi
   180754fd7:	e8 f4 8a 15 02       	call   0x1828adad0
   180754fdc:	84 c0                	test   al,al
   180754fde:	74 29                	je     0x180755009
   180754fe0:	48 8d 05 19 77 3d 02 	lea    rax,[rip+0x23d7719]        # 0x182b2c700
   180754fe7:	c7 45 e0 27 c1 dd 24 	mov    DWORD PTR [rbp-0x20],0x24ddc127
   180754fee:	4c 8d 46 3c          	lea    r8,[rsi+0x3c]
   180754ff2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180754ff6:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180754ffa:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755001:	48 8b cf             	mov    rcx,rdi
   180755004:	e8 67 3a af ff       	call   0x180248a70
   180755009:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755010:	00 
   180755011:	74 0e                	je     0x180755021
   180755013:	33 d2                	xor    edx,edx
   180755015:	48 8b cf             	mov    rcx,rdi
   180755018:	e8 b3 8a 15 02       	call   0x1828adad0
   18075501d:	84 c0                	test   al,al
   18075501f:	74 29                	je     0x18075504a
   180755021:	48 8d 05 f0 76 3d 02 	lea    rax,[rip+0x23d76f0]        # 0x182b2c718
   180755028:	c7 45 e0 b0 3f 24 17 	mov    DWORD PTR [rbp-0x20],0x17243fb0
   18075502f:	4c 8d 46 40          	lea    r8,[rsi+0x40]
   180755033:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755037:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075503b:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755042:	48 8b cf             	mov    rcx,rdi
   180755045:	e8 26 3a af ff       	call   0x180248a70
   18075504a:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755051:	00 
   180755052:	74 0e                	je     0x180755062
   180755054:	33 d2                	xor    edx,edx
   180755056:	48 8b cf             	mov    rcx,rdi
   180755059:	e8 72 8a 15 02       	call   0x1828adad0
   18075505e:	84 c0                	test   al,al
   180755060:	74 23                	je     0x180755085
   180755062:	48 8d 05 c7 76 3d 02 	lea    rax,[rip+0x23d76c7]        # 0x182b2c730
   180755069:	48 c7 45 e0 e6 aa b8 	mov    QWORD PTR [rbp-0x20],0xffffffffe8b8aae6
   180755070:	e8 
   180755071:	4c 8d 46 44          	lea    r8,[rsi+0x44]
   180755075:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755079:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075507d:	48 8b cf             	mov    rcx,rdi
   180755080:	e8 2b 44 af ff       	call   0x1802494b0
   180755085:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075508c:	00 
   18075508d:	74 0e                	je     0x18075509d
   18075508f:	33 d2                	xor    edx,edx
   180755091:	48 8b cf             	mov    rcx,rdi
   180755094:	e8 37 8a 15 02       	call   0x1828adad0
   180755099:	84 c0                	test   al,al
   18075509b:	74 29                	je     0x1807550c6
   18075509d:	48 8d 05 a4 76 3d 02 	lea    rax,[rip+0x23d76a4]        # 0x182b2c748
   1807550a4:	c7 45 e0 13 59 23 6e 	mov    DWORD PTR [rbp-0x20],0x6e235913
   1807550ab:	4c 8d 46 48          	lea    r8,[rsi+0x48]
   1807550af:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807550b3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807550b7:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807550be:	48 8b cf             	mov    rcx,rdi
   1807550c1:	e8 aa 39 af ff       	call   0x180248a70
   1807550c6:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807550cd:	00 
   1807550ce:	74 0e                	je     0x1807550de
   1807550d0:	33 d2                	xor    edx,edx
   1807550d2:	48 8b cf             	mov    rcx,rdi
   1807550d5:	e8 f6 89 15 02       	call   0x1828adad0
   1807550da:	84 c0                	test   al,al
   1807550dc:	74 29                	je     0x180755107
   1807550de:	48 8d 05 7b 76 3d 02 	lea    rax,[rip+0x23d767b]        # 0x182b2c760
   1807550e5:	c7 45 e0 d8 65 64 7e 	mov    DWORD PTR [rbp-0x20],0x7e6465d8
   1807550ec:	4c 8d 46 4c          	lea    r8,[rsi+0x4c]
   1807550f0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807550f4:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807550f8:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807550ff:	48 8b cf             	mov    rcx,rdi
   180755102:	e8 69 39 af ff       	call   0x180248a70
   180755107:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075510e:	00 
   18075510f:	74 0e                	je     0x18075511f
   180755111:	33 d2                	xor    edx,edx
   180755113:	48 8b cf             	mov    rcx,rdi
   180755116:	e8 b5 89 15 02       	call   0x1828adad0
   18075511b:	84 c0                	test   al,al
   18075511d:	74 23                	je     0x180755142
   18075511f:	48 8d 05 5a 76 3d 02 	lea    rax,[rip+0x23d765a]        # 0x182b2c780
   180755126:	48 c7 45 e0 a4 8c 81 	mov    QWORD PTR [rbp-0x20],0xffffffffce818ca4
   18075512d:	ce 
   18075512e:	4c 8d 46 50          	lea    r8,[rsi+0x50]
   180755132:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755136:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075513a:	48 8b cf             	mov    rcx,rdi
   18075513d:	e8 2e 39 af ff       	call   0x180248a70
   180755142:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755149:	00 
   18075514a:	74 0e                	je     0x18075515a
   18075514c:	33 d2                	xor    edx,edx
   18075514e:	48 8b cf             	mov    rcx,rdi
   180755151:	e8 7a 89 15 02       	call   0x1828adad0
   180755156:	84 c0                	test   al,al
   180755158:	74 29                	je     0x180755183
   18075515a:	48 8d 05 3f 76 3d 02 	lea    rax,[rip+0x23d763f]        # 0x182b2c7a0
   180755161:	c7 45 e0 6a f9 f8 04 	mov    DWORD PTR [rbp-0x20],0x4f8f96a
   180755168:	4c 8d 46 54          	lea    r8,[rsi+0x54]
   18075516c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755170:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755174:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075517b:	48 8b cf             	mov    rcx,rdi
   18075517e:	e8 ed 38 af ff       	call   0x180248a70
   180755183:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075518a:	00 
   18075518b:	74 0e                	je     0x18075519b
   18075518d:	33 d2                	xor    edx,edx
   18075518f:	48 8b cf             	mov    rcx,rdi
   180755192:	e8 39 89 15 02       	call   0x1828adad0
   180755197:	84 c0                	test   al,al
   180755199:	74 29                	je     0x1807551c4
   18075519b:	48 8d 05 26 76 3d 02 	lea    rax,[rip+0x23d7626]        # 0x182b2c7c8
   1807551a2:	c7 45 e0 db 89 c0 5e 	mov    DWORD PTR [rbp-0x20],0x5ec089db
   1807551a9:	4c 8d 46 58          	lea    r8,[rsi+0x58]
   1807551ad:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807551b1:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807551b5:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807551bc:	48 8b cf             	mov    rcx,rdi
   1807551bf:	e8 ac 38 af ff       	call   0x180248a70
   1807551c4:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807551cb:	00 
   1807551cc:	74 0e                	je     0x1807551dc
   1807551ce:	33 d2                	xor    edx,edx
   1807551d0:	48 8b cf             	mov    rcx,rdi
   1807551d3:	e8 f8 88 15 02       	call   0x1828adad0
   1807551d8:	84 c0                	test   al,al
   1807551da:	74 23                	je     0x1807551ff
   1807551dc:	48 8d 05 15 76 3d 02 	lea    rax,[rip+0x23d7615]        # 0x182b2c7f8
   1807551e3:	48 c7 45 e0 a9 07 25 	mov    QWORD PTR [rbp-0x20],0xfffffffff42507a9
   1807551ea:	f4 
   1807551eb:	4c 8d 46 5c          	lea    r8,[rsi+0x5c]
   1807551ef:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807551f3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807551f7:	48 8b cf             	mov    rcx,rdi
   1807551fa:	e8 71 38 af ff       	call   0x180248a70
   1807551ff:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755206:	00 
   180755207:	74 0e                	je     0x180755217
   180755209:	33 d2                	xor    edx,edx
   18075520b:	48 8b cf             	mov    rcx,rdi
   18075520e:	e8 bd 88 15 02       	call   0x1828adad0
   180755213:	84 c0                	test   al,al
   180755215:	74 23                	je     0x18075523a
   180755217:	48 8d 05 02 76 3d 02 	lea    rax,[rip+0x23d7602]        # 0x182b2c820
   18075521e:	48 c7 45 e0 ea 5d c0 	mov    QWORD PTR [rbp-0x20],0xffffffffe9c05dea
   180755225:	e9 
   180755226:	4c 8d 46 60          	lea    r8,[rsi+0x60]
   18075522a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   18075522e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755232:	48 8b cf             	mov    rcx,rdi
   180755235:	e8 36 38 af ff       	call   0x180248a70
   18075523a:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755241:	00 
   180755242:	74 0e                	je     0x180755252
   180755244:	33 d2                	xor    edx,edx
   180755246:	48 8b cf             	mov    rcx,rdi
   180755249:	e8 82 88 15 02       	call   0x1828adad0
   18075524e:	84 c0                	test   al,al
   180755250:	74 23                	je     0x180755275
   180755252:	48 8d 05 d7 75 3d 02 	lea    rax,[rip+0x23d75d7]        # 0x182b2c830
   180755259:	48 c7 45 e0 4d c5 75 	mov    QWORD PTR [rbp-0x20],0xffffffffd275c54d
   180755260:	d2 
   180755261:	4c 8d 46 64          	lea    r8,[rsi+0x64]
   180755265:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755269:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075526d:	48 8b cf             	mov    rcx,rdi
   180755270:	e8 fb 37 af ff       	call   0x180248a70
   180755275:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075527c:	00 
   18075527d:	74 0e                	je     0x18075528d
   18075527f:	33 d2                	xor    edx,edx
   180755281:	48 8b cf             	mov    rcx,rdi
   180755284:	e8 47 88 15 02       	call   0x1828adad0
   180755289:	84 c0                	test   al,al
   18075528b:	74 29                	je     0x1807552b6
   18075528d:	48 8d 05 bc 75 3d 02 	lea    rax,[rip+0x23d75bc]        # 0x182b2c850
   180755294:	c7 45 e0 da ee 34 7c 	mov    DWORD PTR [rbp-0x20],0x7c34eeda
   18075529b:	4c 8d 46 68          	lea    r8,[rsi+0x68]
   18075529f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807552a3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807552a7:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807552ae:	48 8b cf             	mov    rcx,rdi
   1807552b1:	e8 ba 37 af ff       	call   0x180248a70
   1807552b6:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807552bd:	00 
   1807552be:	74 0e                	je     0x1807552ce
   1807552c0:	33 d2                	xor    edx,edx
   1807552c2:	48 8b cf             	mov    rcx,rdi
   1807552c5:	e8 06 88 15 02       	call   0x1828adad0
   1807552ca:	84 c0                	test   al,al
   1807552cc:	74 23                	je     0x1807552f1
   1807552ce:	48 8d 05 9b 75 3d 02 	lea    rax,[rip+0x23d759b]        # 0x182b2c870
   1807552d5:	48 c7 45 e0 32 83 cb 	mov    QWORD PTR [rbp-0x20],0xfffffffff4cb8332
   1807552dc:	f4 
   1807552dd:	4c 8d 46 6c          	lea    r8,[rsi+0x6c]
   1807552e1:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807552e5:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807552e9:	48 8b cf             	mov    rcx,rdi
   1807552ec:	e8 7f 37 af ff       	call   0x180248a70
   1807552f1:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807552f8:	00 
   1807552f9:	74 0e                	je     0x180755309
   1807552fb:	33 d2                	xor    edx,edx
   1807552fd:	48 8b cf             	mov    rcx,rdi
   180755300:	e8 cb 87 15 02       	call   0x1828adad0
   180755305:	84 c0                	test   al,al
   180755307:	74 23                	je     0x18075532c
   180755309:	48 8d 05 78 75 3d 02 	lea    rax,[rip+0x23d7578]        # 0x182b2c888
   180755310:	48 c7 45 e0 a0 48 56 	mov    QWORD PTR [rbp-0x20],0xffffffffa05648a0
   180755317:	a0 
   180755318:	4c 8d 46 70          	lea    r8,[rsi+0x70]
   18075531c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755320:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755324:	48 8b cf             	mov    rcx,rdi
   180755327:	e8 44 37 af ff       	call   0x180248a70
   18075532c:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755333:	00 
   180755334:	74 0e                	je     0x180755344
   180755336:	33 d2                	xor    edx,edx
   180755338:	48 8b cf             	mov    rcx,rdi
   18075533b:	e8 90 87 15 02       	call   0x1828adad0
   180755340:	84 c0                	test   al,al
   180755342:	74 23                	je     0x180755367
   180755344:	48 8d 05 55 75 3d 02 	lea    rax,[rip+0x23d7555]        # 0x182b2c8a0
   18075534b:	48 c7 45 e0 40 74 ba 	mov    QWORD PTR [rbp-0x20],0xffffffffc7ba7440
   180755352:	c7 
   180755353:	4c 8d 46 74          	lea    r8,[rsi+0x74]
   180755357:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   18075535b:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075535f:	48 8b cf             	mov    rcx,rdi
   180755362:	e8 09 37 af ff       	call   0x180248a70
   180755367:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075536e:	00 
   18075536f:	74 0e                	je     0x18075537f
   180755371:	33 d2                	xor    edx,edx
   180755373:	48 8b cf             	mov    rcx,rdi
   180755376:	e8 55 87 15 02       	call   0x1828adad0
   18075537b:	84 c0                	test   al,al
   18075537d:	74 23                	je     0x1807553a2
   18075537f:	48 8d 05 3a 75 3d 02 	lea    rax,[rip+0x23d753a]        # 0x182b2c8c0
   180755386:	48 c7 45 e0 4a 1b 99 	mov    QWORD PTR [rbp-0x20],0xffffffff93991b4a
   18075538d:	93 
   18075538e:	4c 8d 46 78          	lea    r8,[rsi+0x78]
   180755392:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755396:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075539a:	48 8b cf             	mov    rcx,rdi
   18075539d:	e8 ce 36 af ff       	call   0x180248a70
   1807553a2:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807553a9:	00 
   1807553aa:	74 0e                	je     0x1807553ba
   1807553ac:	33 d2                	xor    edx,edx
   1807553ae:	48 8b cf             	mov    rcx,rdi
   1807553b1:	e8 1a 87 15 02       	call   0x1828adad0
   1807553b6:	84 c0                	test   al,al
   1807553b8:	74 29                	je     0x1807553e3
   1807553ba:	48 8d 05 0f 75 3d 02 	lea    rax,[rip+0x23d750f]        # 0x182b2c8d0
   1807553c1:	c7 45 e0 83 f4 58 32 	mov    DWORD PTR [rbp-0x20],0x3258f483
   1807553c8:	4c 8d 46 7c          	lea    r8,[rsi+0x7c]
   1807553cc:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807553d0:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807553d4:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807553db:	48 8b cf             	mov    rcx,rdi
   1807553de:	e8 8d 36 af ff       	call   0x180248a70
   1807553e3:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807553ea:	00 
   1807553eb:	74 0e                	je     0x1807553fb
   1807553ed:	33 d2                	xor    edx,edx
   1807553ef:	48 8b cf             	mov    rcx,rdi
   1807553f2:	e8 d9 86 15 02       	call   0x1828adad0
   1807553f7:	84 c0                	test   al,al
   1807553f9:	74 26                	je     0x180755421
   1807553fb:	48 8d 05 e6 74 3d 02 	lea    rax,[rip+0x23d74e6]        # 0x182b2c8e8
   180755402:	48 c7 45 e0 03 2d 25 	mov    QWORD PTR [rbp-0x20],0xffffffff8d252d03
   180755409:	8d 
   18075540a:	4c 8d 86 80 00 00 00 	lea    r8,[rsi+0x80]
   180755411:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755415:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755419:	48 8b cf             	mov    rcx,rdi
   18075541c:	e8 4f 36 af ff       	call   0x180248a70
   180755421:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755428:	00 
   180755429:	74 0e                	je     0x180755439
   18075542b:	33 d2                	xor    edx,edx
   18075542d:	48 8b cf             	mov    rcx,rdi
   180755430:	e8 9b 86 15 02       	call   0x1828adad0
   180755435:	84 c0                	test   al,al
   180755437:	74 26                	je     0x18075545f
   180755439:	48 8d 05 c0 74 3d 02 	lea    rax,[rip+0x23d74c0]        # 0x182b2c900
   180755440:	48 c7 45 e0 2c 33 f7 	mov    QWORD PTR [rbp-0x20],0xffffffffd3f7332c
   180755447:	d3 
   180755448:	4c 8d 86 84 00 00 00 	lea    r8,[rsi+0x84]
   18075544f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755453:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755457:	48 8b cf             	mov    rcx,rdi
   18075545a:	e8 11 36 af ff       	call   0x180248a70
   18075545f:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755466:	00 
   180755467:	74 0e                	je     0x180755477
   180755469:	33 d2                	xor    edx,edx
   18075546b:	48 8b cf             	mov    rcx,rdi
   18075546e:	e8 5d 86 15 02       	call   0x1828adad0
   180755473:	84 c0                	test   al,al
   180755475:	74 2c                	je     0x1807554a3
   180755477:	48 8d 05 aa 74 3d 02 	lea    rax,[rip+0x23d74aa]        # 0x182b2c928
   18075547e:	c7 45 e0 ba 87 56 16 	mov    DWORD PTR [rbp-0x20],0x165687ba
   180755485:	4c 8d 86 88 00 00 00 	lea    r8,[rsi+0x88]
   18075548c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755490:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755494:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075549b:	48 8b cf             	mov    rcx,rdi
   18075549e:	e8 cd 35 af ff       	call   0x180248a70
   1807554a3:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807554aa:	00 
   1807554ab:	74 0e                	je     0x1807554bb
   1807554ad:	33 d2                	xor    edx,edx
   1807554af:	48 8b cf             	mov    rcx,rdi
   1807554b2:	e8 19 86 15 02       	call   0x1828adad0
   1807554b7:	84 c0                	test   al,al
   1807554b9:	74 2c                	je     0x1807554e7
   1807554bb:	48 8d 05 7e 74 3d 02 	lea    rax,[rip+0x23d747e]        # 0x182b2c940
   1807554c2:	c7 45 e0 c4 f8 02 67 	mov    DWORD PTR [rbp-0x20],0x6702f8c4
   1807554c9:	4c 8d 86 8c 00 00 00 	lea    r8,[rsi+0x8c]
   1807554d0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807554d4:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807554d8:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807554df:	48 8b cf             	mov    rcx,rdi
   1807554e2:	e8 89 35 af ff       	call   0x180248a70
   1807554e7:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807554ee:	00 
   1807554ef:	74 0e                	je     0x1807554ff
   1807554f1:	33 d2                	xor    edx,edx
   1807554f3:	48 8b cf             	mov    rcx,rdi
   1807554f6:	e8 d5 85 15 02       	call   0x1828adad0
   1807554fb:	84 c0                	test   al,al
   1807554fd:	74 26                	je     0x180755525
   1807554ff:	48 8d 05 52 74 3d 02 	lea    rax,[rip+0x23d7452]        # 0x182b2c958
   180755506:	48 c7 45 e0 3b 86 fa 	mov    QWORD PTR [rbp-0x20],0xffffffffddfa863b
   18075550d:	dd 
   18075550e:	4c 8d 86 90 00 00 00 	lea    r8,[rsi+0x90]
   180755515:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755519:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075551d:	48 8b cf             	mov    rcx,rdi
   180755520:	e8 8b 3f af ff       	call   0x1802494b0
   180755525:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075552c:	00 
   18075552d:	74 0e                	je     0x18075553d
   18075552f:	33 d2                	xor    edx,edx
   180755531:	48 8b cf             	mov    rcx,rdi
   180755534:	e8 97 85 15 02       	call   0x1828adad0
   180755539:	84 c0                	test   al,al
   18075553b:	74 26                	je     0x180755563
   18075553d:	48 8d 05 24 74 3d 02 	lea    rax,[rip+0x23d7424]        # 0x182b2c968
   180755544:	48 c7 45 e0 91 22 21 	mov    QWORD PTR [rbp-0x20],0xffffffffa3212291
   18075554b:	a3 
   18075554c:	4c 8d 86 91 00 00 00 	lea    r8,[rsi+0x91]
   180755553:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755557:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075555b:	48 8b cf             	mov    rcx,rdi
   18075555e:	e8 4d 3f af ff       	call   0x1802494b0
   180755563:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075556a:	00 
   18075556b:	74 0e                	je     0x18075557b
   18075556d:	33 d2                	xor    edx,edx
   18075556f:	48 8b cf             	mov    rcx,rdi
   180755572:	e8 59 85 15 02       	call   0x1828adad0
   180755577:	84 c0                	test   al,al
   180755579:	74 2c                	je     0x1807555a7
   18075557b:	48 8d 05 fe 73 3d 02 	lea    rax,[rip+0x23d73fe]        # 0x182b2c980
   180755582:	c7 45 e0 d1 fe 9a 30 	mov    DWORD PTR [rbp-0x20],0x309afed1
   180755589:	4c 8d 86 94 00 00 00 	lea    r8,[rsi+0x94]
   180755590:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755594:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755598:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075559f:	48 8b cf             	mov    rcx,rdi
   1807555a2:	e8 c9 34 af ff       	call   0x180248a70
   1807555a7:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807555ae:	00 
   1807555af:	74 0e                	je     0x1807555bf
   1807555b1:	33 d2                	xor    edx,edx
   1807555b3:	48 8b cf             	mov    rcx,rdi
   1807555b6:	e8 15 85 15 02       	call   0x1828adad0
   1807555bb:	84 c0                	test   al,al
   1807555bd:	74 26                	je     0x1807555e5
   1807555bf:	48 8d 05 ca 73 3d 02 	lea    rax,[rip+0x23d73ca]        # 0x182b2c990
   1807555c6:	48 c7 45 e0 6e 1d c5 	mov    QWORD PTR [rbp-0x20],0xffffffff87c51d6e
   1807555cd:	87 
   1807555ce:	4c 8d 86 98 00 00 00 	lea    r8,[rsi+0x98]
   1807555d5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807555d9:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807555dd:	48 8b cf             	mov    rcx,rdi
   1807555e0:	e8 8b 34 af ff       	call   0x180248a70
   1807555e5:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807555ec:	00 
   1807555ed:	74 0e                	je     0x1807555fd
   1807555ef:	33 d2                	xor    edx,edx
   1807555f1:	48 8b cf             	mov    rcx,rdi
   1807555f4:	e8 d7 84 15 02       	call   0x1828adad0
   1807555f9:	84 c0                	test   al,al
   1807555fb:	74 26                	je     0x180755623
   1807555fd:	48 8d 05 ac 73 3d 02 	lea    rax,[rip+0x23d73ac]        # 0x182b2c9b0
   180755604:	48 c7 45 e0 f7 7a 4c 	mov    QWORD PTR [rbp-0x20],0xffffffffa54c7af7
   18075560b:	a5 
   18075560c:	4c 8d 86 9c 00 00 00 	lea    r8,[rsi+0x9c]
   180755613:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755617:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075561b:	48 8b cf             	mov    rcx,rdi
   18075561e:	e8 4d 34 af ff       	call   0x180248a70
   180755623:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075562a:	00 
   18075562b:	74 0e                	je     0x18075563b
   18075562d:	33 d2                	xor    edx,edx
   18075562f:	48 8b cf             	mov    rcx,rdi
   180755632:	e8 99 84 15 02       	call   0x1828adad0
   180755637:	84 c0                	test   al,al
   180755639:	74 26                	je     0x180755661
   18075563b:	48 8d 05 7e 73 3d 02 	lea    rax,[rip+0x23d737e]        # 0x182b2c9c0
   180755642:	48 c7 45 e0 46 a3 79 	mov    QWORD PTR [rbp-0x20],0xfffffffff879a346
   180755649:	f8 
   18075564a:	4c 8d 86 a0 00 00 00 	lea    r8,[rsi+0xa0]
   180755651:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755655:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755659:	48 8b cf             	mov    rcx,rdi
   18075565c:	e8 4f 3e af ff       	call   0x1802494b0
   180755661:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755668:	00 
   180755669:	74 0e                	je     0x180755679
   18075566b:	33 d2                	xor    edx,edx
   18075566d:	48 8b cf             	mov    rcx,rdi
   180755670:	e8 5b 84 15 02       	call   0x1828adad0
   180755675:	84 c0                	test   al,al
   180755677:	74 2c                	je     0x1807556a5
   180755679:	48 8d 05 50 73 3d 02 	lea    rax,[rip+0x23d7350]        # 0x182b2c9d0
   180755680:	c7 45 e0 d8 db e7 66 	mov    DWORD PTR [rbp-0x20],0x66e7dbd8
   180755687:	4c 8d 86 a1 00 00 00 	lea    r8,[rsi+0xa1]
   18075568e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755692:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755696:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075569d:	48 8b cf             	mov    rcx,rdi
   1807556a0:	e8 0b 3e af ff       	call   0x1802494b0
   1807556a5:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807556ac:	00 
   1807556ad:	74 0e                	je     0x1807556bd
   1807556af:	33 d2                	xor    edx,edx
   1807556b1:	48 8b cf             	mov    rcx,rdi
   1807556b4:	e8 17 84 15 02       	call   0x1828adad0
   1807556b9:	84 c0                	test   al,al
   1807556bb:	74 26                	je     0x1807556e3
   1807556bd:	48 8d 05 1c 73 3d 02 	lea    rax,[rip+0x23d731c]        # 0x182b2c9e0
   1807556c4:	48 c7 45 e0 8b 7c 8c 	mov    QWORD PTR [rbp-0x20],0xfffffffff68c7c8b
   1807556cb:	f6 
   1807556cc:	4c 8d 86 a4 00 00 00 	lea    r8,[rsi+0xa4]
   1807556d3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807556d7:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807556db:	48 8b cf             	mov    rcx,rdi
   1807556de:	e8 bd 32 af ff       	call   0x1802489a0
   1807556e3:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807556ea:	00 
   1807556eb:	74 0e                	je     0x1807556fb
   1807556ed:	33 d2                	xor    edx,edx
   1807556ef:	48 8b cf             	mov    rcx,rdi
   1807556f2:	e8 d9 83 15 02       	call   0x1828adad0
   1807556f7:	84 c0                	test   al,al
   1807556f9:	74 2c                	je     0x180755727
   1807556fb:	48 8d 05 f6 72 3d 02 	lea    rax,[rip+0x23d72f6]        # 0x182b2c9f8
   180755702:	c7 45 e0 b8 9a 4e 23 	mov    DWORD PTR [rbp-0x20],0x234e9ab8
   180755709:	4c 8d 86 a8 00 00 00 	lea    r8,[rsi+0xa8]
   180755710:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755714:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755718:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075571f:	48 8b cf             	mov    rcx,rdi
   180755722:	e8 49 33 af ff       	call   0x180248a70
   180755727:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075572e:	00 
   18075572f:	74 0e                	je     0x18075573f
   180755731:	33 d2                	xor    edx,edx
   180755733:	48 8b cf             	mov    rcx,rdi
   180755736:	e8 95 83 15 02       	call   0x1828adad0
   18075573b:	84 c0                	test   al,al
   18075573d:	74 26                	je     0x180755765
   18075573f:	48 8d 05 ca 72 3d 02 	lea    rax,[rip+0x23d72ca]        # 0x182b2ca10
   180755746:	48 c7 45 e0 7f a8 5a 	mov    QWORD PTR [rbp-0x20],0xfffffffff45aa87f
   18075574d:	f4 
   18075574e:	4c 8d 86 ac 00 00 00 	lea    r8,[rsi+0xac]
   180755755:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755759:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075575d:	48 8b cf             	mov    rcx,rdi
   180755760:	e8 0b 33 af ff       	call   0x180248a70
   180755765:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075576c:	00 
   18075576d:	74 0e                	je     0x18075577d
   18075576f:	33 d2                	xor    edx,edx
   180755771:	48 8b cf             	mov    rcx,rdi
   180755774:	e8 57 83 15 02       	call   0x1828adad0
   180755779:	84 c0                	test   al,al
   18075577b:	74 2c                	je     0x1807557a9
   18075577d:	48 8d 05 9c 72 3d 02 	lea    rax,[rip+0x23d729c]        # 0x182b2ca20
   180755784:	c7 45 e0 6c cc 86 5d 	mov    DWORD PTR [rbp-0x20],0x5d86cc6c
   18075578b:	4c 8d 86 b0 00 00 00 	lea    r8,[rsi+0xb0]
   180755792:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755796:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   18075579a:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807557a1:	48 8b cf             	mov    rcx,rdi
   1807557a4:	e8 c7 32 af ff       	call   0x180248a70
   1807557a9:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807557b0:	00 
   1807557b1:	74 0e                	je     0x1807557c1
   1807557b3:	33 d2                	xor    edx,edx
   1807557b5:	48 8b cf             	mov    rcx,rdi
   1807557b8:	e8 13 83 15 02       	call   0x1828adad0
   1807557bd:	84 c0                	test   al,al
   1807557bf:	74 2c                	je     0x1807557ed
   1807557c1:	48 8d 05 70 72 3d 02 	lea    rax,[rip+0x23d7270]        # 0x182b2ca38
   1807557c8:	c7 45 e0 98 0d 6e 5c 	mov    DWORD PTR [rbp-0x20],0x5c6e0d98
   1807557cf:	4c 8d 86 b4 00 00 00 	lea    r8,[rsi+0xb4]
   1807557d6:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807557da:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807557de:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807557e5:	48 8b cf             	mov    rcx,rdi
   1807557e8:	e8 83 32 af ff       	call   0x180248a70
   1807557ed:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807557f4:	00 
   1807557f5:	74 0e                	je     0x180755805
   1807557f7:	33 d2                	xor    edx,edx
   1807557f9:	48 8b cf             	mov    rcx,rdi
   1807557fc:	e8 cf 82 15 02       	call   0x1828adad0
   180755801:	84 c0                	test   al,al
   180755803:	74 2c                	je     0x180755831
   180755805:	48 8d 05 44 72 3d 02 	lea    rax,[rip+0x23d7244]        # 0x182b2ca50
   18075580c:	c7 45 e0 d7 30 de 08 	mov    DWORD PTR [rbp-0x20],0x8de30d7
   180755813:	4c 8d 86 b8 00 00 00 	lea    r8,[rsi+0xb8]
   18075581a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   18075581e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755822:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755829:	48 8b cf             	mov    rcx,rdi
   18075582c:	e8 3f 32 af ff       	call   0x180248a70
   180755831:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755838:	00 
   180755839:	74 0e                	je     0x180755849
   18075583b:	33 d2                	xor    edx,edx
   18075583d:	48 8b cf             	mov    rcx,rdi
   180755840:	e8 8b 82 15 02       	call   0x1828adad0
   180755845:	84 c0                	test   al,al
   180755847:	74 26                	je     0x18075586f
   180755849:	48 8d 05 20 72 3d 02 	lea    rax,[rip+0x23d7220]        # 0x182b2ca70
   180755850:	48 c7 45 e0 99 43 d8 	mov    QWORD PTR [rbp-0x20],0xffffffff9ed84399
   180755857:	9e 
   180755858:	4c 8d 86 bc 00 00 00 	lea    r8,[rsi+0xbc]
   18075585f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755863:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755867:	48 8b cf             	mov    rcx,rdi
   18075586a:	e8 01 32 af ff       	call   0x180248a70
   18075586f:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755876:	00 
   180755877:	74 0e                	je     0x180755887
   180755879:	33 d2                	xor    edx,edx
   18075587b:	48 8b cf             	mov    rcx,rdi
   18075587e:	e8 4d 82 15 02       	call   0x1828adad0
   180755883:	84 c0                	test   al,al
   180755885:	74 26                	je     0x1807558ad
   180755887:	48 8d 05 02 72 3d 02 	lea    rax,[rip+0x23d7202]        # 0x182b2ca90
   18075588e:	48 c7 45 e0 f7 44 d0 	mov    QWORD PTR [rbp-0x20],0xffffffffd6d044f7
   180755895:	d6 
   180755896:	4c 8d 86 c0 00 00 00 	lea    r8,[rsi+0xc0]
   18075589d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807558a1:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807558a5:	48 8b cf             	mov    rcx,rdi
   1807558a8:	e8 c3 31 af ff       	call   0x180248a70
   1807558ad:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807558b4:	00 
   1807558b5:	74 0e                	je     0x1807558c5
   1807558b7:	33 d2                	xor    edx,edx
   1807558b9:	48 8b cf             	mov    rcx,rdi
   1807558bc:	e8 0f 82 15 02       	call   0x1828adad0
   1807558c1:	84 c0                	test   al,al
   1807558c3:	74 2c                	je     0x1807558f1
   1807558c5:	48 8d 05 dc 71 3d 02 	lea    rax,[rip+0x23d71dc]        # 0x182b2caa8
   1807558cc:	c7 45 e0 0d 03 17 5c 	mov    DWORD PTR [rbp-0x20],0x5c17030d
   1807558d3:	4c 8d 86 c4 00 00 00 	lea    r8,[rsi+0xc4]
   1807558da:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807558de:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807558e2:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807558e9:	48 8b cf             	mov    rcx,rdi
   1807558ec:	e8 7f 31 af ff       	call   0x180248a70
   1807558f1:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807558f8:	00 
   1807558f9:	74 0e                	je     0x180755909
   1807558fb:	33 d2                	xor    edx,edx
   1807558fd:	48 8b cf             	mov    rcx,rdi
   180755900:	e8 cb 81 15 02       	call   0x1828adad0
   180755905:	84 c0                	test   al,al
   180755907:	74 26                	je     0x18075592f
   180755909:	48 8d 05 b0 71 3d 02 	lea    rax,[rip+0x23d71b0]        # 0x182b2cac0
   180755910:	48 c7 45 e0 28 0a 83 	mov    QWORD PTR [rbp-0x20],0xffffffffa5830a28
   180755917:	a5 
   180755918:	4c 8d 86 c8 00 00 00 	lea    r8,[rsi+0xc8]
   18075591f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755923:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755927:	48 8b cf             	mov    rcx,rdi
   18075592a:	e8 41 31 af ff       	call   0x180248a70
   18075592f:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755936:	00 
   180755937:	74 0e                	je     0x180755947
   180755939:	33 d2                	xor    edx,edx
   18075593b:	48 8b cf             	mov    rcx,rdi
   18075593e:	e8 8d 81 15 02       	call   0x1828adad0
   180755943:	84 c0                	test   al,al
   180755945:	74 2c                	je     0x180755973
   180755947:	48 8d 05 82 71 3d 02 	lea    rax,[rip+0x23d7182]        # 0x182b2cad0
   18075594e:	c7 45 e0 a8 c2 8a 14 	mov    DWORD PTR [rbp-0x20],0x148ac2a8
   180755955:	4c 8d 86 cc 00 00 00 	lea    r8,[rsi+0xcc]
   18075595c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755960:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755964:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   18075596b:	48 8b cf             	mov    rcx,rdi
   18075596e:	e8 fd 30 af ff       	call   0x180248a70
   180755973:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   18075597a:	00 
   18075597b:	74 0e                	je     0x18075598b
   18075597d:	33 d2                	xor    edx,edx
   18075597f:	48 8b cf             	mov    rcx,rdi
   180755982:	e8 49 81 15 02       	call   0x1828adad0
   180755987:	84 c0                	test   al,al
   180755989:	74 2c                	je     0x1807559b7
   18075598b:	48 8d 05 4e 71 3d 02 	lea    rax,[rip+0x23d714e]        # 0x182b2cae0
   180755992:	c7 45 e0 96 2a d1 11 	mov    DWORD PTR [rbp-0x20],0x11d12a96
   180755999:	4c 8d 86 d0 00 00 00 	lea    r8,[rsi+0xd0]
   1807559a0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807559a4:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807559a8:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   1807559af:	48 8b cf             	mov    rcx,rdi
   1807559b2:	e8 b9 30 af ff       	call   0x180248a70
   1807559b7:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807559be:	00 
   1807559bf:	74 0e                	je     0x1807559cf
   1807559c1:	33 d2                	xor    edx,edx
   1807559c3:	48 8b cf             	mov    rcx,rdi
   1807559c6:	e8 05 81 15 02       	call   0x1828adad0
   1807559cb:	84 c0                	test   al,al
   1807559cd:	74 26                	je     0x1807559f5
   1807559cf:	48 8d 05 22 71 3d 02 	lea    rax,[rip+0x23d7122]        # 0x182b2caf8
   1807559d6:	48 c7 45 e0 ac 37 db 	mov    QWORD PTR [rbp-0x20],0xffffffff9cdb37ac
   1807559dd:	9c 
   1807559de:	4c 8d 86 d4 00 00 00 	lea    r8,[rsi+0xd4]
   1807559e5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   1807559e9:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   1807559ed:	48 8b cf             	mov    rcx,rdi
   1807559f0:	e8 7b 30 af ff       	call   0x180248a70
   1807559f5:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   1807559fc:	00 
   1807559fd:	74 0e                	je     0x180755a0d
   1807559ff:	33 d2                	xor    edx,edx
   180755a01:	48 8b cf             	mov    rcx,rdi
   180755a04:	e8 c7 80 15 02       	call   0x1828adad0
   180755a09:	84 c0                	test   al,al
   180755a0b:	74 26                	je     0x180755a33
   180755a0d:	48 8d 05 f4 70 3d 02 	lea    rax,[rip+0x23d70f4]        # 0x182b2cb08
   180755a14:	48 c7 45 e0 90 84 50 	mov    QWORD PTR [rbp-0x20],0xffffffff84508490
   180755a1b:	84 
   180755a1c:	4c 8d 86 d8 00 00 00 	lea    r8,[rsi+0xd8]
   180755a23:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755a27:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755a2b:	48 8b cf             	mov    rcx,rdi
   180755a2e:	e8 3d 30 af ff       	call   0x180248a70
   180755a33:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755a3a:	00 
   180755a3b:	74 0e                	je     0x180755a4b
   180755a3d:	33 d2                	xor    edx,edx
   180755a3f:	48 8b cf             	mov    rcx,rdi
   180755a42:	e8 89 80 15 02       	call   0x1828adad0
   180755a47:	84 c0                	test   al,al
   180755a49:	74 2c                	je     0x180755a77
   180755a4b:	48 8d 05 ce 70 3d 02 	lea    rax,[rip+0x23d70ce]        # 0x182b2cb20
   180755a52:	c7 45 e0 76 0a 07 0f 	mov    DWORD PTR [rbp-0x20],0xf070a76
   180755a59:	4c 8d 86 dc 00 00 00 	lea    r8,[rsi+0xdc]
   180755a60:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755a64:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755a68:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755a6f:	48 8b cf             	mov    rcx,rdi
   180755a72:	e8 f9 2f af ff       	call   0x180248a70
   180755a77:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755a7e:	00 
   180755a7f:	74 0e                	je     0x180755a8f
   180755a81:	33 d2                	xor    edx,edx
   180755a83:	48 8b cf             	mov    rcx,rdi
   180755a86:	e8 45 80 15 02       	call   0x1828adad0
   180755a8b:	84 c0                	test   al,al
   180755a8d:	74 26                	je     0x180755ab5
   180755a8f:	48 8d 05 a2 70 3d 02 	lea    rax,[rip+0x23d70a2]        # 0x182b2cb38
   180755a96:	48 c7 45 e0 8f 1b 2f 	mov    QWORD PTR [rbp-0x20],0xffffffffc12f1b8f
   180755a9d:	c1 
   180755a9e:	4c 8d 86 e0 00 00 00 	lea    r8,[rsi+0xe0]
   180755aa5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755aa9:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755aad:	48 8b cf             	mov    rcx,rdi
   180755ab0:	e8 bb 2f af ff       	call   0x180248a70
   180755ab5:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755abc:	00 
   180755abd:	74 0e                	je     0x180755acd
   180755abf:	33 d2                	xor    edx,edx
   180755ac1:	48 8b cf             	mov    rcx,rdi
   180755ac4:	e8 07 80 15 02       	call   0x1828adad0
   180755ac9:	84 c0                	test   al,al
   180755acb:	74 2c                	je     0x180755af9
   180755acd:	48 8d 05 84 70 3d 02 	lea    rax,[rip+0x23d7084]        # 0x182b2cb58
   180755ad4:	c7 45 e0 52 ab 43 19 	mov    DWORD PTR [rbp-0x20],0x1943ab52
   180755adb:	4c 8d 86 e4 00 00 00 	lea    r8,[rsi+0xe4]
   180755ae2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755ae6:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755aea:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755af1:	48 8b cf             	mov    rcx,rdi
   180755af4:	e8 a7 2e af ff       	call   0x1802489a0
   180755af9:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755b00:	00 
   180755b01:	74 0e                	je     0x180755b11
   180755b03:	33 d2                	xor    edx,edx
   180755b05:	48 8b cf             	mov    rcx,rdi
   180755b08:	e8 c3 7f 15 02       	call   0x1828adad0
   180755b0d:	84 c0                	test   al,al
   180755b0f:	74 2c                	je     0x180755b3d
   180755b11:	48 8d 05 58 70 3d 02 	lea    rax,[rip+0x23d7058]        # 0x182b2cb70
   180755b18:	c7 45 e0 91 8f 94 7c 	mov    DWORD PTR [rbp-0x20],0x7c948f91
   180755b1f:	4c 8d 86 e8 00 00 00 	lea    r8,[rsi+0xe8]
   180755b26:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755b2a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755b2e:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755b35:	48 8b cf             	mov    rcx,rdi
   180755b38:	e8 63 2e af ff       	call   0x1802489a0
   180755b3d:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755b44:	00 
   180755b45:	74 0e                	je     0x180755b55
   180755b47:	33 d2                	xor    edx,edx
   180755b49:	48 8b cf             	mov    rcx,rdi
   180755b4c:	e8 7f 7f 15 02       	call   0x1828adad0
   180755b51:	84 c0                	test   al,al
   180755b53:	74 2c                	je     0x180755b81
   180755b55:	48 8d 05 2c 70 3d 02 	lea    rax,[rip+0x23d702c]        # 0x182b2cb88
   180755b5c:	c7 45 e0 77 0b 53 0d 	mov    DWORD PTR [rbp-0x20],0xd530b77
   180755b63:	4c 8d 86 ec 00 00 00 	lea    r8,[rsi+0xec]
   180755b6a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755b6e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755b72:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755b79:	48 8b cf             	mov    rcx,rdi
   180755b7c:	e8 1f 2e af ff       	call   0x1802489a0
   180755b81:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755b88:	00 
   180755b89:	74 0e                	je     0x180755b99
   180755b8b:	33 d2                	xor    edx,edx
   180755b8d:	48 8b cf             	mov    rcx,rdi
   180755b90:	e8 3b 7f 15 02       	call   0x1828adad0
   180755b95:	84 c0                	test   al,al
   180755b97:	74 26                	je     0x180755bbf
   180755b99:	48 8d 05 00 70 3d 02 	lea    rax,[rip+0x23d7000]        # 0x182b2cba0
   180755ba0:	48 c7 45 e0 d4 2e b9 	mov    QWORD PTR [rbp-0x20],0xffffffffc9b92ed4
   180755ba7:	c9 
   180755ba8:	4c 8d 86 f0 00 00 00 	lea    r8,[rsi+0xf0]
   180755baf:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755bb3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755bb7:	48 8b cf             	mov    rcx,rdi
   180755bba:	e8 e1 2d af ff       	call   0x1802489a0
   180755bbf:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755bc6:	00 
   180755bc7:	74 0e                	je     0x180755bd7
   180755bc9:	33 d2                	xor    edx,edx
   180755bcb:	48 8b cf             	mov    rcx,rdi
   180755bce:	e8 fd 7e 15 02       	call   0x1828adad0
   180755bd3:	84 c0                	test   al,al
   180755bd5:	74 26                	je     0x180755bfd
   180755bd7:	48 8d 05 da 6f 3d 02 	lea    rax,[rip+0x23d6fda]        # 0x182b2cbb8
   180755bde:	48 c7 45 e0 f6 6b e0 	mov    QWORD PTR [rbp-0x20],0xffffffff9fe06bf6
   180755be5:	9f 
   180755be6:	4c 8d 86 f4 00 00 00 	lea    r8,[rsi+0xf4]
   180755bed:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755bf1:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755bf5:	48 8b cf             	mov    rcx,rdi
   180755bf8:	e8 a3 2d af ff       	call   0x1802489a0
   180755bfd:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755c04:	00 
   180755c05:	74 0e                	je     0x180755c15
   180755c07:	33 d2                	xor    edx,edx
   180755c09:	48 8b cf             	mov    rcx,rdi
   180755c0c:	e8 bf 7e 15 02       	call   0x1828adad0
   180755c11:	84 c0                	test   al,al
   180755c13:	74 26                	je     0x180755c3b
   180755c15:	48 8d 05 b4 6f 3d 02 	lea    rax,[rip+0x23d6fb4]        # 0x182b2cbd0
   180755c1c:	48 c7 45 e0 d5 25 5e 	mov    QWORD PTR [rbp-0x20],0xfffffffffc5e25d5
   180755c23:	fc 
   180755c24:	4c 8d 86 f8 00 00 00 	lea    r8,[rsi+0xf8]
   180755c2b:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755c2f:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755c33:	48 8b cf             	mov    rcx,rdi
   180755c36:	e8 35 2e af ff       	call   0x180248a70
   180755c3b:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755c42:	00 
   180755c43:	74 0e                	je     0x180755c53
   180755c45:	33 d2                	xor    edx,edx
   180755c47:	48 8b cf             	mov    rcx,rdi
   180755c4a:	e8 81 7e 15 02       	call   0x1828adad0
   180755c4f:	84 c0                	test   al,al
   180755c51:	74 2c                	je     0x180755c7f
   180755c53:	48 8d 05 8e 6f 3d 02 	lea    rax,[rip+0x23d6f8e]        # 0x182b2cbe8
   180755c5a:	c7 45 e0 4e cf 1a 22 	mov    DWORD PTR [rbp-0x20],0x221acf4e
   180755c61:	4c 8d 86 fc 00 00 00 	lea    r8,[rsi+0xfc]
   180755c68:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755c6c:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755c70:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755c77:	48 8b cf             	mov    rcx,rdi
   180755c7a:	e8 f1 2d af ff       	call   0x180248a70
   180755c7f:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755c86:	00 
   180755c87:	74 0e                	je     0x180755c97
   180755c89:	33 d2                	xor    edx,edx
   180755c8b:	48 8b cf             	mov    rcx,rdi
   180755c8e:	e8 3d 7e 15 02       	call   0x1828adad0
   180755c93:	84 c0                	test   al,al
   180755c95:	74 2c                	je     0x180755cc3
   180755c97:	48 8d 05 5a 6f 3d 02 	lea    rax,[rip+0x23d6f5a]        # 0x182b2cbf8
   180755c9e:	c7 45 e0 52 bf 33 69 	mov    DWORD PTR [rbp-0x20],0x6933bf52
   180755ca5:	4c 8d 86 00 01 00 00 	lea    r8,[rsi+0x100]
   180755cac:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755cb0:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755cb4:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755cbb:	48 8b cf             	mov    rcx,rdi
   180755cbe:	e8 ad 2d af ff       	call   0x180248a70
   180755cc3:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755cca:	00 
   180755ccb:	74 0e                	je     0x180755cdb
   180755ccd:	33 d2                	xor    edx,edx
   180755ccf:	48 8b cf             	mov    rcx,rdi
   180755cd2:	e8 f9 7d 15 02       	call   0x1828adad0
   180755cd7:	84 c0                	test   al,al
   180755cd9:	74 2c                	je     0x180755d07
   180755cdb:	48 8d 05 2e 6f 3d 02 	lea    rax,[rip+0x23d6f2e]        # 0x182b2cc10
   180755ce2:	c7 45 e0 88 0e 7f 46 	mov    DWORD PTR [rbp-0x20],0x467f0e88
   180755ce9:	4c 8d 86 04 01 00 00 	lea    r8,[rsi+0x104]
   180755cf0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755cf4:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755cf8:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755cff:	48 8b cf             	mov    rcx,rdi
   180755d02:	e8 a9 37 af ff       	call   0x1802494b0
   180755d07:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755d0e:	00 
   180755d0f:	74 0e                	je     0x180755d1f
   180755d11:	33 d2                	xor    edx,edx
   180755d13:	48 8b cf             	mov    rcx,rdi
   180755d16:	e8 b5 7d 15 02       	call   0x1828adad0
   180755d1b:	84 c0                	test   al,al
   180755d1d:	74 26                	je     0x180755d45
   180755d1f:	48 8d 05 02 6f 3d 02 	lea    rax,[rip+0x23d6f02]        # 0x182b2cc28
   180755d26:	48 c7 45 e0 56 3d 34 	mov    QWORD PTR [rbp-0x20],0xffffffffa7343d56
   180755d2d:	a7 
   180755d2e:	4c 8d 86 08 01 00 00 	lea    r8,[rsi+0x108]
   180755d35:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755d39:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755d3d:	48 8b cf             	mov    rcx,rdi
   180755d40:	e8 2b 2d af ff       	call   0x180248a70
   180755d45:	48 83 bf 40 01 00 00 	cmp    QWORD PTR [rdi+0x140],0x0
   180755d4c:	00 
   180755d4d:	74 0e                	je     0x180755d5d
   180755d4f:	33 d2                	xor    edx,edx
   180755d51:	48 8b cf             	mov    rcx,rdi
   180755d54:	e8 77 7d 15 02       	call   0x1828adad0
   180755d59:	84 c0                	test   al,al
   180755d5b:	74 2c                	je     0x180755d89
   180755d5d:	48 8d 05 dc 6e 3d 02 	lea    rax,[rip+0x23d6edc]        # 0x182b2cc40
   180755d64:	c7 45 e0 8f 9f 86 51 	mov    DWORD PTR [rbp-0x20],0x51869f8f
   180755d6b:	4c 8d 86 0c 01 00 00 	lea    r8,[rsi+0x10c]
   180755d72:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
   180755d76:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
   180755d7a:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
   180755d81:	48 8b cf             	mov    rcx,rdi
   180755d84:	e8 17 2c af ff       	call   0x1802489a0
   180755d89:	48 81 c4 80 00 00 00 	add    rsp,0x80
   180755d90:	5f                   	pop    rdi
   180755d91:	5e                   	pop    rsi
   180755d92:	5d                   	pop    rbp
   180755d93:	c3                   	ret
   180755d94:	cc                   	int3
   180755d95:	cc                   	int3
   180755d96:	cc                   	int3
   180755d97:	cc                   	int3
   180755d98:	cc                   	int3
   180755d99:	cc                   	int3
   180755d9a:	cc                   	int3
   180755d9b:	cc                   	int3
   180755d9c:	cc                   	int3
   180755d9d:	cc                   	int3
   180755d9e:	cc                   	int3
   180755d9f:	cc                   	int3
   180755da0:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180755da5:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
   180755daa:	48 89 7c 24 18       	mov    QWORD PTR [rsp+0x18],rdi
   180755daf:	41 56                	push   r14
   180755db1:	48 81 ec b0 03 00 00 	sub    rsp,0x3b0
   180755db8:	48 8d 8c 24 a0 02 00 	lea    rcx,[rsp+0x2a0]
   180755dbf:	00 
   180755dc0:	e8 eb d7 fd ff       	call   0x1807335b0
   180755dc5:	65 48 8b 0c 25 58 00 	mov    rcx,QWORD PTR gs:0x58
   180755dcc:	00 00 
   180755dce:	48 8b f0             	mov    rsi,rax
   180755dd1:	8b 15 29 5e e5 03    	mov    edx,DWORD PTR [rip+0x3e55e29]        # 0x1845abc00
   180755dd7:	b8 48 4b 00 00       	mov    eax,0x4b48
   180755ddc:	4c 8b 34 d1          	mov    r14,QWORD PTR [rcx+rdx*8]
   180755de0:	4c 03 f0             	add    r14,rax
   180755de3:	41 8b 0e             	mov    ecx,DWORD PTR [r14]
   180755de6:	39 0d 54 33 50 03    	cmp    DWORD PTR [rip+0x3503354],ecx        # 0x183c59140
   180755dec:	0f 8f d0 01 00 00    	jg     0x180755fc2
   180755df2:	33 d2                	xor    edx,edx
   180755df4:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   180755df9:	e8 e2 65 15 02       	call   0x1828ac3e0
   180755dfe:	48                   	rex.W
   180755dff:	8d                   	.byte 0x8d
