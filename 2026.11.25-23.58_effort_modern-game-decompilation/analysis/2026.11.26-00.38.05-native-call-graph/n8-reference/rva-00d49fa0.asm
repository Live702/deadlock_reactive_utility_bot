
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d49fa0 <.text+0xd48fa0>:
   180d49fa0:	40 57                	rex push rdi
   180d49fa2:	48 83 ec 20          	sub    rsp,0x20
   180d49fa6:	48 8b f9             	mov    rdi,rcx
   180d49fa9:	e8 22 5e 8a ff       	call   0x1805efdd0
   180d49fae:	48 85 c0             	test   rax,rax
   180d49fb1:	74 28                	je     0x180d49fdb
   180d49fb3:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d49fb6:	48 8b cf             	mov    rcx,rdi

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d49fb9 <.text+0xd48fb9>:
   180d49fb9:	48 89 5c 24 30       	mov    QWORD PTR [rsp+0x30],rbx
   180d49fbe:	48 8b 98 a8 0d 00 00 	mov    rbx,QWORD PTR [rax+0xda8]
   180d49fc5:	e8 06 5e 8a ff       	call   0x1805efdd0
   180d49fca:	48 8b d0             	mov    rdx,rax
   180d49fcd:	48 8b cf             	mov    rcx,rdi
   180d49fd0:	ff d3                	call   rbx
   180d49fd2:	48 8b 5c 24 30       	mov    rbx,QWORD PTR [rsp+0x30]
   180d49fd7:	84 c0                	test   al,al
   180d49fd9:	74 47                	je     0x180d4a022

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d49fdb <.text+0xd48fdb>:
   180d49fdb:	48 8b 8f 40 0d 00 00 	mov    rcx,QWORD PTR [rdi+0xd40]
   180d49fe2:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d49fe5:	ff 90 e8 00 00 00    	call   QWORD PTR [rax+0xe8]
   180d49feb:	84 c0                	test   al,al
   180d49fed:	75 33                	jne    0x180d4a022
   180d49fef:	48 8b 57 10          	mov    rdx,QWORD PTR [rdi+0x10]
   180d49ff3:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   180d49ff8:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d49ffb:	e8 20 43 cc ff       	call   0x180a0e320
   180d4a000:	48 8d 8f 64 15 00 00 	lea    rcx,[rdi+0x1564]
   180d4a007:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   180d4a00c:	48 8d 54 24 38       	lea    rdx,[rsp+0x38]
   180d4a011:	e8 aa 99 50 ff       	call   0x1802539c0
   180d4a016:	80 38 ff             	cmp    BYTE PTR [rax],0xff
   180d4a019:	0f 94 c0             	sete   al
   180d4a01c:	48 83 c4 20          	add    rsp,0x20
   180d4a020:	5f                   	pop    rdi
   180d4a021:	c3                   	ret
   180d4a022:	b0 01                	mov    al,0x1
   180d4a024:	48 83 c4 20          	add    rsp,0x20
   180d4a028:	5f                   	pop    rdi
   180d4a029:	c3                   	ret
