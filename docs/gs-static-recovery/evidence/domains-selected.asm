
# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-454210.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000454210 <.data+0x54210>:
  454210:	push   rbp
  454211:	mov    rbp,rsp
  454214:	add    rsp,0xffffffffffffff80
  454218:	mov    QWORD PTR [rbp-0x78],rdi
  45421c:	mov    DWORD PTR [rbp-0x7c],esi
  45421f:	mov    eax,edx
  454221:	mov    BYTE PTR [rbp-0x80],al
  454224:	mov    DWORD PTR [rbp-0x24],0x0
  45422b:	cmp    DWORD PTR [rbp-0x7c],0x0
  45422f:	jle    0x45423a
  454231:	cmp    DWORD PTR [rbp-0x7c],0x707
  454238:	jle    0x454244
  45423a:	mov    eax,0x0
  45423f:	jmp    0x454426
  454244:	mov    rax,QWORD PTR [rbp-0x78]
  454248:	mov    rax,QWORD PTR [rax+0x80]
  45424f:	mov    edx,DWORD PTR [rbp-0x7c]
  454252:	mov    esi,edx
  454254:	mov    rdi,rax
  454257:	call   0x67b9ec
  45425c:	mov    QWORD PTR [rbp-0x20],rax
  454260:	cmp    QWORD PTR [rbp-0x20],0x0
  454265:	je     0x4543fa
  45426b:	mov    rax,QWORD PTR [rbp-0x20]
  45426f:	mov    eax,DWORD PTR [rax]
  454271:	test   eax,eax
  454273:	je     0x4543fa
  454279:	mov    rax,QWORD PTR [rbp-0x20]
  45427d:	mov    eax,DWORD PTR [rax]
  45427f:	add    eax,0xb
  454282:	mov    edi,eax
  454284:	call   0x4a2e48
  454289:	mov    QWORD PTR [rbp-0x18],rax
  45428d:	mov    rax,QWORD PTR [rbp-0x18]
  454291:	mov    rax,QWORD PTR [rax]
  454294:	add    rax,0x18
  454298:	mov    rax,QWORD PTR [rax]
  45429b:	mov    rdx,QWORD PTR [rbp-0x18]
  45429f:	mov    rdi,rdx
  4542a2:	call   rax
  4542a4:	mov    QWORD PTR [rbp-0x10],rax
  4542a8:	mov    rax,QWORD PTR [rbp-0x10]
  4542ac:	mov    QWORD PTR [rbp-0x8],rax
  4542b0:	mov    rax,QWORD PTR [rbp-0x8]
  4542b4:	mov    BYTE PTR [rax],0xb
  4542b7:	mov    edx,DWORD PTR [rbp-0x7c]
  4542ba:	mov    rax,QWORD PTR [rbp-0x8]
  4542be:	mov    DWORD PTR [rax+0x5],edx
  4542c1:	mov    rax,QWORD PTR [rbp-0x8]
  4542c5:	movzx  edx,BYTE PTR [rbp-0x80]
  4542c9:	mov    BYTE PTR [rax+0x9],dl
  4542cc:	mov    rax,QWORD PTR [rbp-0x20]
  4542d0:	mov    eax,DWORD PTR [rax]
  4542d2:	mov    edx,eax
  4542d4:	mov    rax,QWORD PTR [rbp-0x8]
  4542d8:	mov    DWORD PTR [rax+0x1],edx
  4542db:	mov    rax,QWORD PTR [rbp-0x20]
  4542df:	mov    eax,DWORD PTR [rax]
  4542e1:	movsxd rdx,eax
  4542e4:	mov    rax,QWORD PTR [rbp-0x10]
  4542e8:	lea    rcx,[rax+0xa]
  4542ec:	mov    rax,QWORD PTR [rbp-0x20]
  4542f0:	mov    rsi,rax
  4542f3:	mov    rdi,rcx
  4542f6:	call   0x44bfc8
  4542fb:	mov    rax,QWORD PTR [rbp-0x18]
  4542ff:	mov    rax,QWORD PTR [rax]
  454302:	add    rax,0x20
  454306:	mov    rax,QWORD PTR [rax]
  454309:	mov    rdx,QWORD PTR [rbp-0x18]
  45430d:	mov    rdi,rdx
  454310:	call   rax
  454312:	mov    edx,eax
  454314:	mov    rax,QWORD PTR [rbp-0x10]
  454318:	mov    rsi,rax
  45431b:	mov    edi,0x1f66120
  454320:	call   0x48edfe
  454325:	cmp    QWORD PTR [rbp-0x18],0x0
  45432a:	je     0x45434b
  45432c:	mov    rax,QWORD PTR [rbp-0x18]
  454330:	mov    rax,QWORD PTR [rax]
  454333:	add    rax,0x10
  454337:	mov    rax,QWORD PTR [rax]
  45433a:	mov    rdx,QWORD PTR [rbp-0x18]
  45433e:	mov    rdi,rdx
  454341:	call   rax
  454343:	mov    QWORD PTR [rbp-0x18],0x0
  45434b:	mov    rax,QWORD PTR [rbp-0x78]
  45434f:	mov    rax,QWORD PTR [rax+0x80]
  454356:	mov    ecx,DWORD PTR [rbp-0x7c]
  454359:	mov    edx,0x2
  45435e:	mov    esi,ecx
  454360:	mov    rdi,rax
  454363:	call   0x67c6be
  454368:	mov    rax,QWORD PTR [rbp-0x78]
  45436c:	mov    rax,QWORD PTR [rax+0x80]
  454373:	mov    edx,DWORD PTR [rbp-0x7c]
  454376:	mov    ecx,edx
  454378:	mov    edx,0x1357488
  45437d:	mov    esi,0x0
  454382:	mov    rdi,rax
  454385:	mov    eax,0x0
  45438a:	call   0x67d8dc
  45438f:	mov    eax,DWORD PTR [rbp-0x7c]
  454392:	movsxd rcx,eax
  454395:	lea    rdx,[rbp-0x50]
  454399:	mov    rax,QWORD PTR [rip+0x1b075e0]        # 0x1f5b980
  4543a0:	mov    esi,0x0
  4543a5:	mov    rdi,rax
  4543a8:	call   0x675556
  4543ad:	mov    eax,DWORD PTR [rbp-0x7c]
  4543b0:	movsxd rcx,eax
  4543b3:	lea    rdx,[rbp-0x70]
  4543b7:	mov    rax,QWORD PTR [rip+0x1b075c2]        # 0x1f5b980
  4543be:	mov    esi,0x2
  4543c3:	mov    rdi,rax
  4543c6:	call   0x675556
  4543cb:	movzx  eax,BYTE PTR [rbp-0x80]
  4543cf:	lea    rcx,[rbp-0x50]
  4543d3:	lea    rdx,[rbp-0x70]
  4543d7:	mov    r8,rcx
  4543da:	mov    rcx,rdx
  4543dd:	mov    edx,eax
  4543df:	mov    esi,0x13574b0
  4543e4:	mov    edi,0x6
  4543e9:	mov    eax,0x0
  4543ee:	call   0xf6029c
  4543f3:	mov    eax,0x1
  4543f8:	jmp    0x454426
  4543fa:	mov    rax,QWORD PTR [rbp-0x78]
  4543fe:	mov    rax,QWORD PTR [rax+0x80]
  454405:	mov    edx,DWORD PTR [rbp-0x7c]
  454408:	mov    ecx,edx
  45440a:	mov    edx,0x1357500
  45440f:	mov    esi,0x1
  454414:	mov    rdi,rax
  454417:	mov    eax,0x0
  45441c:	call   0x67d8dc
  454421:	mov    eax,0x0
  454426:	leave
  454427:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-4d47dc.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004d47dc <.data+0xd47dc>:
  4d47dc:	push   rbp
  4d47dd:	mov    rbp,rsp
  4d47e0:	mov    QWORD PTR [rbp-0x8],rdi
  4d47e4:	mov    rax,QWORD PTR [rbp-0x8]
  4d47e8:	mov    rax,QWORD PTR [rax+0x10]
  4d47ec:	test   rax,rax
  4d47ef:	je     0x4d4805
  4d47f1:	mov    rax,QWORD PTR [rbp-0x8]
  4d47f5:	mov    rax,QWORD PTR [rax+0x8]
  4d47f9:	test   rax,rax
  4d47fc:	je     0x4d4805
  4d47fe:	mov    eax,0x1
  4d4803:	jmp    0x4d480a
  4d4805:	mov    eax,0x0
  4d480a:	movzx  eax,al
  4d480d:	leave
  4d480e:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-4d4810.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004d4810 <.data+0xd4810>:
  4d4810:	push   rbp
  4d4811:	mov    rbp,rsp
  4d4814:	sub    rsp,0x10
  4d4818:	mov    QWORD PTR [rbp-0x8],rdi
  4d481c:	mov    QWORD PTR [rbp-0x10],rsi
  4d4820:	mov    rax,QWORD PTR [rbp-0x8]
  4d4824:	lea    rdx,[rax+0x18]
  4d4828:	mov    rax,QWORD PTR [rbp-0x10]
  4d482c:	mov    rsi,rax
  4d482f:	mov    rdi,rdx
  4d4832:	call   0x4d4770
  4d4837:	leave
  4d4838:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-4ddfec.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004ddfec <.data+0xddfec>:
  4ddfec:	push   rbp
  4ddfed:	mov    rbp,rsp
  4ddff0:	sub    rsp,0x10
  4ddff4:	mov    QWORD PTR [rbp-0x8],rdi
  4ddff8:	mov    rax,QWORD PTR [rbp-0x8]
  4ddffc:	mov    eax,DWORD PTR [rax+0x178]
  4de002:	test   eax,eax
  4de004:	jg     0x4de00d
  4de006:	mov    eax,0x0
  4de00b:	jmp    0x4de039
  4de00d:	mov    rax,QWORD PTR [rbp-0x8]
  4de011:	add    rax,0x47120
  4de017:	mov    rdi,rax
  4de01a:	call   0x51f644
  4de01f:	test   eax,eax
  4de021:	setne  al
  4de024:	test   al,al
  4de026:	je     0x4de034
  4de028:	mov    rax,QWORD PTR [rbp-0x8]
  4de02c:	add    rax,0x47120
  4de032:	jmp    0x4de039
  4de034:	mov    eax,0x0
  4de039:	leave
  4de03a:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-4e3452.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004e3452 <.data+0xe3452>:
  4e3452:	push   rbp
  4e3453:	mov    rbp,rsp
  4e3456:	sub    rsp,0x20
  4e345a:	mov    QWORD PTR [rbp-0x18],rdi
  4e345e:	mov    rax,QWORD PTR [rbp-0x18]
  4e3462:	mov    eax,DWORD PTR [rax+0x178]
  4e3468:	test   eax,eax
  4e346a:	jle    0x4e349f
  4e346c:	mov    rax,QWORD PTR [rbp-0x18]
  4e3470:	mov    edx,DWORD PTR [rax+0x178]
  4e3476:	mov    rax,QWORD PTR [rip+0x19ab04b]        # 0x1e8e4c8
  4e347d:	mov    rax,QWORD PTR [rax+0x12a9e8]
  4e3484:	mov    esi,edx
  4e3486:	mov    rdi,rax
  4e3489:	call   0x4bb42e
  4e348e:	mov    QWORD PTR [rbp-0x8],rax
  4e3492:	cmp    QWORD PTR [rbp-0x8],0x0
  4e3497:	je     0x4e349f
  4e3499:	mov    rax,QWORD PTR [rbp-0x8]
  4e349d:	jmp    0x4e34a4
  4e349f:	mov    eax,0x0
  4e34a4:	leave
  4e34a5:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-4e709e.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004e709e <.data+0xe709e>:
  4e709e:	push   rbp
  4e709f:	mov    rbp,rsp
  4e70a2:	sub    rsp,0x30
  4e70a6:	mov    QWORD PTR [rbp-0x28],rdi
  4e70aa:	mov    rax,QWORD PTR [rbp-0x28]
  4e70ae:	add    rax,0x5fa0
  4e70b4:	mov    rdi,rax
  4e70b7:	call   0x4d47dc
  4e70bc:	test   eax,eax
  4e70be:	sete   al
  4e70c1:	test   al,al
  4e70c3:	je     0x4e70f5
  4e70c5:	mov    rax,QWORD PTR [rbp-0x28]
  4e70c9:	mov    DWORD PTR [rax+0x5fc4],0x2
  4e70d3:	mov    rax,QWORD PTR [rbp-0x28]
  4e70d7:	lea    rdx,[rax+0x5fa0]
  4e70de:	mov    rax,QWORD PTR [rbp-0x28]
  4e70e2:	add    rax,0x5f70
  4e70e8:	mov    rsi,rdx
  4e70eb:	mov    rdi,rax
  4e70ee:	call   0x4d4810
  4e70f3:	jmp    0x4e7174
  4e70f5:	mov    rax,QWORD PTR [rbp-0x28]
  4e70f9:	mov    rdi,rax
  4e70fc:	call   0x4e3452
  4e7101:	mov    QWORD PTR [rbp-0x10],rax
  4e7105:	cmp    QWORD PTR [rbp-0x10],0x0
  4e710a:	je     0x4e7118
  4e710c:	mov    rax,QWORD PTR [rbp-0x10]
  4e7110:	add    rax,0xac
  4e7116:	jmp    0x4e711f
  4e7118:	lea    rax,[rip+0xe7cbb7]        # 0x1363cd6
  4e711f:	mov    QWORD PTR [rbp-0x8],rax
  4e7123:	mov    rax,QWORD PTR [rbp-0x28]
  4e7127:	lea    rdx,[rax+0x380]
  4e712e:	mov    rax,QWORD PTR [rbp-0x8]
  4e7132:	mov    rcx,rax
  4e7135:	lea    rsi,[rip+0xe7cb9c]        # 0x1363cd8
  4e713c:	mov    edi,0x4
  4e7141:	mov    eax,0x0
  4e7146:	call   0xf6029c
  4e714b:	mov    rax,QWORD PTR [rbp-0x28]
  4e714f:	mov    rdi,rax
  4e7152:	call   0x4dcef4
  4e7157:	mov    DWORD PTR [rbp-0x14],eax
  4e715a:	lea    rax,[rbp-0x14]
  4e715e:	mov    rsi,rax
  4e7161:	mov    rax,QWORD PTR [rip+0x19a7360]        # 0x1e8e4c8
  4e7168:	lea    rdi,[rax+0x1a2f28]
  4e716f:	call   0x4f4954
  4e7174:	leave
  4e7175:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-4e76b6.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004e76b6 <.data+0xe76b6>:
  4e76b6:	push   rbp
  4e76b7:	mov    rbp,rsp
  4e76ba:	sub    rsp,0x10
  4e76be:	mov    QWORD PTR [rbp-0x8],rdi
  4e76c2:	mov    DWORD PTR [rbp-0xc],esi
  4e76c5:	mov    rax,QWORD PTR [rbp-0x8]
  4e76c9:	lea    rdx,[rax+0x68f8]
  4e76d0:	mov    eax,DWORD PTR [rbp-0xc]
  4e76d3:	mov    esi,eax
  4e76d5:	mov    rdi,rdx
  4e76d8:	call   0x7e61e2
  4e76dd:	leave
  4e76de:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-4e76e0.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004e76e0 <.data+0xe76e0>:
  4e76e0:	push   rbp
  4e76e1:	mov    rbp,rsp
  4e76e4:	push   rbx
  4e76e5:	sub    rsp,0x38
  4e76e9:	mov    QWORD PTR [rbp-0x28],rdi
  4e76ed:	mov    DWORD PTR [rbp-0x2c],esi
  4e76f0:	mov    DWORD PTR [rbp-0x30],edx
  4e76f3:	mov    DWORD PTR [rbp-0x34],ecx
  4e76f6:	mov    DWORD PTR [rbp-0x38],r8d
  4e76fa:	mov    DWORD PTR [rbp-0x14],0x0
  4e7701:	mov    rax,QWORD PTR [rbp-0x28]
  4e7705:	lea    rbx,[rax+0x68f8]
  4e770c:	mov    esi,DWORD PTR [rbp-0x38]
  4e770f:	mov    ecx,DWORD PTR [rbp-0x34]
  4e7712:	mov    edx,DWORD PTR [rbp-0x30]
  4e7715:	mov    eax,DWORD PTR [rbp-0x2c]
  4e7718:	mov    r8d,esi
  4e771b:	mov    esi,eax
  4e771d:	mov    rdi,rbx
  4e7720:	call   0x7e6212
  4e7725:	mov    DWORD PTR [rbp-0x14],eax
  4e7728:	mov    eax,DWORD PTR [rbp-0x14]
  4e772b:	add    rsp,0x38
  4e772f:	pop    rbx
  4e7730:	leave
  4e7731:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-4ead6e.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004ead6e <.data+0xead6e>:
  4ead6e:	push   rbp
  4ead6f:	mov    rbp,rsp
  4ead72:	push   r13
  4ead74:	push   r12
  4ead76:	push   rbx
  4ead77:	sub    rsp,0x7c8
  4ead7e:	mov    QWORD PTR [rbp-0x798],rdi
  4ead85:	mov    QWORD PTR [rbp-0x7a0],rsi
  4ead8c:	mov    QWORD PTR [rbp-0x7a8],rdx
  4ead93:	mov    QWORD PTR [rbp-0x7b0],rcx
  4ead9a:	lea    rax,[rip+0x1cab107]        # 0x2195ea8
  4eada1:	movzx  eax,BYTE PTR [rax]
  4eada4:	test   al,al
  4eada6:	jne    0x4eae06
  4eada8:	lea    rdi,[rip+0x1cab0f9]        # 0x2195ea8
  4eadaf:	call   0x44b2f8
  4eadb4:	test   eax,eax
  4eadb6:	setne  al
  4eadb9:	test   al,al
  4eadbb:	je     0x4eae06
  4eadbd:	mov    ebx,0x0
  4eadc2:	lea    rdi,[rip+0xe792af]        # 0x1364078
  4eadc9:	call   0xf5680b
  4eadce:	mov    DWORD PTR [rip+0x1cab0dc],eax        # 0x2195eb0
  4eadd4:	lea    rdi,[rip+0x1cab0cd]        # 0x2195ea8
  4eaddb:	call   0x44b648
  4eade0:	jmp    0x4eae06
  4eade2:	mov    r12d,edx
  4eade5:	mov    r13,rax
  4eade8:	test   bl,bl
  4eadea:	jne    0x4eadf8
  4eadec:	lea    rdi,[rip+0x1cab0b5]        # 0x2195ea8
  4eadf3:	call   0x44b418
  4eadf8:	mov    rax,r13
  4eadfb:	movsxd rdx,r12d
  4eadfe:	mov    rdi,rax
  4eae01:	call   0x44b828
  4eae06:	mov    DWORD PTR [rbp-0x68],0x0
  4eae0d:	mov    DWORD PTR [rbp-0x64],0x0
  4eae14:	mov    DWORD PTR [rbp-0x60],0x0
  4eae1b:	mov    DWORD PTR [rbp-0x5c],0x0
  4eae22:	mov    QWORD PTR [rbp-0x58],0x0
  4eae2a:	mov    DWORD PTR [rbp-0x50],0x0
  4eae31:	mov    DWORD PTR [rbp-0x4c],0x0
  4eae38:	mov    BYTE PTR [rbp-0x45],0x0
  4eae3c:	lea    rax,[rbp-0xa0]
  4eae43:	mov    edx,0x20
  4eae48:	mov    esi,0x0
  4eae4d:	mov    rdi,rax
  4eae50:	call   0x44b268
  4eae55:	cmp    QWORD PTR [rbp-0x7a0],0x0
  4eae5d:	je     0x4ebac9
  4eae63:	cmp    QWORD PTR [rbp-0x7a8],0x0
  4eae6b:	je     0x4ebac9
  4eae71:	mov    rax,QWORD PTR [rbp-0x798]
  4eae78:	mov    rdi,rax
  4eae7b:	call   0x4e3452
  4eae80:	mov    QWORD PTR [rbp-0x58],rax
  4eae84:	cmp    QWORD PTR [rbp-0x58],0x0
  4eae89:	je     0x4ebac9
  4eae8f:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eae96:	mov    eax,DWORD PTR [rax+0xc]
  4eae99:	mov    DWORD PTR [rbp-0x60],eax
  4eae9c:	cmp    DWORD PTR [rbp-0x60],0x0
  4eaea0:	jle    0x4ebac9
  4eaea6:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eaead:	mov    eax,DWORD PTR [rax+0x10]
  4eaeb0:	cmp    eax,0xffffffff
  4eaeb3:	jne    0x4eaec5
  4eaeb5:	mov    DWORD PTR [rbp-0x50],0x0
  4eaebc:	mov    DWORD PTR [rbp-0x4c],0x63
  4eaec3:	jmp    0x4eaf10
  4eaec5:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eaecc:	mov    eax,DWORD PTR [rax+0x10]
  4eaecf:	mov    DWORD PTR [rbp-0x7b8],eax
  4eaed5:	mov    edx,0x51eb851f
  4eaeda:	mov    eax,DWORD PTR [rbp-0x7b8]
  4eaee0:	mul    edx
  4eaee2:	mov    eax,edx
  4eaee4:	shr    eax,0x5
  4eaee7:	mov    DWORD PTR [rbp-0x50],eax
  4eaeea:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eaef1:	mov    eax,DWORD PTR [rax+0x10]
  4eaef4:	mov    ecx,eax
  4eaef6:	mov    edx,0x51eb851f
  4eaefb:	mov    eax,ecx
  4eaefd:	mul    edx
  4eaeff:	mov    eax,edx
  4eaf01:	shr    eax,0x5
  4eaf04:	imul   eax,eax,0x64
  4eaf07:	mov    edx,ecx
  4eaf09:	sub    edx,eax
  4eaf0b:	mov    eax,edx
  4eaf0d:	mov    DWORD PTR [rbp-0x4c],eax
  4eaf10:	mov    DWORD PTR [rbp-0x44],0x0
  4eaf17:	jmp    0x4eba92
  4eaf1c:	lea    rax,[rbp-0x790]
  4eaf23:	mov    rdi,rax
  4eaf26:	call   0x74ab04
  4eaf2b:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eaf32:	mov    ebx,DWORD PTR [rax+0x38]
  4eaf35:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eaf3c:	mov    ecx,DWORD PTR [rax+0x8]
  4eaf3f:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eaf46:	mov    edx,DWORD PTR [rax+0x4]
  4eaf49:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eaf50:	mov    eax,DWORD PTR [rax]
  4eaf52:	lea    rsi,[rbp-0x790]
  4eaf59:	mov    r9,rsi
  4eaf5c:	mov    r8d,ebx
  4eaf5f:	mov    esi,eax
  4eaf61:	mov    rax,QWORD PTR [rip+0x19a3560]        # 0x1e8e4c8
  4eaf68:	lea    rdi,[rax+0x12aa00]
  4eaf6f:	call   0x77aea6
  4eaf74:	lea    rax,[rbp-0x790]
  4eaf7b:	mov    rdi,rax
  4eaf7e:	call   0x74cfbe
  4eaf83:	mov    ebx,eax
  4eaf85:	lea    rax,[rbp-0x790]
  4eaf8c:	mov    rdi,rax
  4eaf8f:	call   0x74cf86
  4eaf94:	mov    r12d,eax
  4eaf97:	lea    rax,[rbp-0x790]
  4eaf9e:	mov    rdi,rax
  4eafa1:	call   0x74cf50
  4eafa6:	mov    edx,eax
  4eafa8:	movzx  eax,WORD PTR [rbp-0x71c]
  4eafaf:	cwde
  4eafb0:	lea    rcx,[rbp-0x790]
  4eafb7:	lea    rdi,[rcx+0x55a]
  4eafbe:	lea    rcx,[rbp-0x790]
  4eafc5:	lea    rsi,[rcx+0x554]
  4eafcc:	mov    DWORD PTR [rsp],ebx
  4eafcf:	mov    r9d,r12d
  4eafd2:	mov    r8d,edx
  4eafd5:	mov    ecx,eax
  4eafd7:	mov    rdx,rdi
  4eafda:	mov    rax,QWORD PTR [rip+0x19a34e7]        # 0x1e8e4c8
  4eafe1:	lea    rdi,[rax+0x12aa00]
  4eafe8:	call   0x77d028
  4eafed:	mov    DWORD PTR [rbp-0x5c],eax
  4eaff0:	mov    DWORD PTR [rbp-0x3c],0x0
  4eaff7:	jmp    0x4eb29b
  4eaffc:	lea    rax,[rbp-0x790]
  4eb003:	mov    rdi,rax
  4eb006:	call   0x74cf50
  4eb00b:	cmp    eax,0x2
  4eb00e:	jne    0x4eb038
  4eb010:	lea    rax,[rbp-0x790]
  4eb017:	mov    rdi,rax
  4eb01a:	call   0x74cf86
  4eb01f:	cmp    eax,0x4
  4eb022:	je     0x4eb07a
  4eb024:	lea    rax,[rbp-0x790]
  4eb02b:	mov    rdi,rax
  4eb02e:	call   0x74cf86
  4eb033:	cmp    eax,0x14
  4eb036:	je     0x4eb07a
  4eb038:	lea    rax,[rbp-0x790]
  4eb03f:	mov    rdi,rax
  4eb042:	call   0x74cf50
  4eb047:	test   eax,eax
  4eb049:	jne    0x4eb073
  4eb04b:	lea    rax,[rbp-0x790]
  4eb052:	mov    rdi,rax
  4eb055:	call   0x74cf86
  4eb05a:	cmp    eax,0x6b
  4eb05d:	je     0x4eb07a
  4eb05f:	lea    rax,[rbp-0x790]
  4eb066:	mov    rdi,rax
  4eb069:	call   0x74cf86
  4eb06e:	cmp    eax,0x70
  4eb071:	je     0x4eb07a
  4eb073:	mov    eax,0x1
  4eb078:	jmp    0x4eb07f
  4eb07a:	mov    eax,0x0
  4eb07f:	test   al,al
  4eb081:	je     0x4eb297
  4eb087:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb08a:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb091:	movsxd rdx,edx
  4eb094:	add    rdx,0x4
  4eb098:	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  4eb09c:	cmp    eax,0xffffffff
  4eb09f:	jge    0x4eb0ab
  4eb0a1:	mov    ebx,0x0
  4eb0a6:	jmp    0x4eba75
  4eb0ab:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb0ae:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb0b5:	movsxd rdx,edx
  4eb0b8:	add    rdx,0x8
  4eb0bc:	mov    eax,DWORD PTR [rax+rdx*4]
  4eb0bf:	cmp    eax,0xffffffff
  4eb0c2:	jge    0x4eb0ce
  4eb0c4:	mov    ebx,0x0
  4eb0c9:	jmp    0x4eba75
  4eb0ce:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb0d1:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb0d8:	movsxd rdx,edx
  4eb0db:	add    rdx,0x4
  4eb0df:	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  4eb0e3:	cmp    eax,0xffffffff
  4eb0e6:	je     0x4eb293
  4eb0ec:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb0ef:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb0f6:	movsxd rdx,edx
  4eb0f9:	add    rdx,0x8
  4eb0fd:	mov    eax,DWORD PTR [rax+rdx*4]
  4eb100:	cmp    eax,0xffffffff
  4eb103:	je     0x4eb296
  4eb109:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb10c:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb113:	movsxd rdx,edx
  4eb116:	add    rdx,0x8
  4eb11a:	mov    eax,DWORD PTR [rax+rdx*4]
  4eb11d:	test   eax,eax
  4eb11f:	jne    0x4eb165
  4eb121:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb124:	mov    ecx,DWORD PTR [rbp-0x3c]
  4eb127:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb12e:	movsxd rcx,ecx
  4eb131:	add    rcx,0x4
  4eb135:	mov    eax,DWORD PTR [rax+rcx*4+0x4]
  4eb139:	movsxd rdx,edx
  4eb13c:	add    rdx,0x2a8
  4eb143:	mov    WORD PTR [rbp+rdx*2-0x78c],ax
  4eb14b:	mov    eax,DWORD PTR [rbp-0x3c]
  4eb14e:	cdqe
  4eb150:	add    rax,0x2a8
  4eb156:	mov    WORD PTR [rbp+rax*2-0x786],0x800
  4eb160:	jmp    0x4eb297
  4eb165:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb168:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb16f:	movsxd rdx,edx
  4eb172:	add    rdx,0x8
  4eb176:	mov    eax,DWORD PTR [rax+rdx*4]
  4eb179:	cmp    eax,0x7
  4eb17c:	jg     0x4eb1e6
  4eb17e:	mov    ecx,DWORD PTR [rbp-0x3c]
  4eb181:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb184:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb18b:	movsxd rdx,edx
  4eb18e:	add    rdx,0x4
  4eb192:	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  4eb196:	lea    edx,[rax+0x4000]
  4eb19c:	movsxd rax,ecx
  4eb19f:	add    rax,0x2a8
  4eb1a5:	mov    WORD PTR [rbp+rax*2-0x78c],dx
  4eb1ad:	mov    ecx,DWORD PTR [rbp-0x3c]
  4eb1b0:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb1b3:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb1ba:	movsxd rdx,edx
  4eb1bd:	add    rdx,0x8
  4eb1c1:	mov    eax,DWORD PTR [rax+rdx*4]
  4eb1c4:	mov    edx,eax
  4eb1c6:	shl    edx,0xb
  4eb1c9:	movsxd rax,ecx
  4eb1cc:	add    rax,0x2a8
  4eb1d2:	mov    WORD PTR [rbp+rax*2-0x786],dx
  4eb1da:	mov    DWORD PTR [rbp-0x5c],0x1
  4eb1e1:	jmp    0x4eb297
  4eb1e6:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb1e9:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb1f0:	movsxd rdx,edx
  4eb1f3:	add    rdx,0x8
  4eb1f7:	mov    eax,DWORD PTR [rax+rdx*4]
  4eb1fa:	cmp    eax,0xe
  4eb1fd:	jg     0x4eb267
  4eb1ff:	mov    ecx,DWORD PTR [rbp-0x3c]
  4eb202:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb205:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb20c:	movsxd rdx,edx
  4eb20f:	add    rdx,0x4
  4eb213:	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  4eb217:	lea    edx,[rax-0x8000]
  4eb21d:	movsxd rax,ecx
  4eb220:	add    rax,0x2a8
  4eb226:	mov    WORD PTR [rbp+rax*2-0x78c],dx
  4eb22e:	mov    ecx,DWORD PTR [rbp-0x3c]
  4eb231:	mov    edx,DWORD PTR [rbp-0x3c]
  4eb234:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb23b:	movsxd rdx,edx
  4eb23e:	add    rdx,0x8
  4eb242:	mov    eax,DWORD PTR [rax+rdx*4]
  4eb245:	sub    eax,0x7
  4eb248:	mov    edx,eax
  4eb24a:	shl    edx,0xb
  4eb24d:	movsxd rax,ecx
  4eb250:	add    rax,0x2a8
  4eb256:	mov    WORD PTR [rbp+rax*2-0x786],dx
  4eb25e:	mov    DWORD PTR [rbp-0x5c],0x1
  4eb265:	jmp    0x4eb297
  4eb267:	mov    eax,DWORD PTR [rbp-0x3c]
  4eb26a:	cdqe
  4eb26c:	add    rax,0x2a8
  4eb272:	mov    WORD PTR [rbp+rax*2-0x78c],0x0
  4eb27c:	mov    eax,DWORD PTR [rbp-0x3c]
  4eb27f:	cdqe
  4eb281:	add    rax,0x2a8
  4eb287:	mov    WORD PTR [rbp+rax*2-0x786],0x0
  4eb291:	jmp    0x4eb297
  4eb293:	nop
  4eb294:	jmp    0x4eb297
  4eb296:	nop
  4eb297:	add    DWORD PTR [rbp-0x3c],0x1
  4eb29b:	cmp    DWORD PTR [rbp-0x3c],0x2
  4eb29f:	setle  al
  4eb2a2:	test   al,al
  4eb2a4:	jne    0x4eaffc
  4eb2aa:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb2b1:	mov    eax,DWORD PTR [rax+0x2c]
  4eb2b4:	test   eax,eax
  4eb2b6:	js     0x4eb2d9
  4eb2b8:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb2bf:	mov    eax,DWORD PTR [rax+0x2c]
  4eb2c2:	cmp    eax,0x5
  4eb2c5:	jg     0x4eb2d9
  4eb2c7:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb2ce:	mov    eax,DWORD PTR [rax+0x2c]
  4eb2d1:	mov    DWORD PTR [rbp-0x720],eax
  4eb2d7:	jmp    0x4eb2f9
  4eb2d9:	lea    rax,[rbp-0x790]
  4eb2e0:	mov    rdi,rax
  4eb2e3:	call   0x74d1fe
  4eb2e8:	xor    eax,0x1
  4eb2eb:	test   al,al
  4eb2ed:	je     0x4eb2f9
  4eb2ef:	mov    DWORD PTR [rbp-0x720],0x0
  4eb2f9:	cmp    DWORD PTR [rbp-0x4c],0x63
  4eb2fd:	jne    0x4eb31f
  4eb2ff:	cmp    DWORD PTR [rbp-0x5c],0x0
  4eb303:	sete   al
  4eb306:	movzx  edx,al
  4eb309:	lea    rax,[rbp-0x790]
  4eb310:	mov    esi,0x1
  4eb315:	mov    rdi,rax
  4eb318:	call   0x74cee6
  4eb31d:	jmp    0x4eb33d
  4eb31f:	cmp    DWORD PTR [rbp-0x4c],0x0
  4eb323:	setne  al
  4eb326:	movzx  edx,al
  4eb329:	lea    rax,[rbp-0x790]
  4eb330:	mov    esi,0x1
  4eb335:	mov    rdi,rax
  4eb338:	call   0x74cee6
  4eb33d:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb344:	mov    eax,DWORD PTR [rax+0x30]
  4eb347:	test   eax,eax
  4eb349:	jle    0x4eb35b
  4eb34b:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb352:	mov    eax,DWORD PTR [rax+0x30]
  4eb355:	mov    BYTE PTR [rbp-0x210],al
  4eb35b:	mov    DWORD PTR [rbp-0x70],0x1
  4eb362:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb369:	mov    eax,DWORD PTR [rax]
  4eb36b:	cmp    eax,0x1
  4eb36e:	je     0x4eb382
  4eb370:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb377:	mov    eax,DWORD PTR [rax]
  4eb379:	cmp    eax,0x2
  4eb37c:	jne    0x4eb4b3
  4eb382:	cmp    DWORD PTR [rbp-0x60],0x1
  4eb386:	jle    0x4eb4b3
  4eb38c:	mov    eax,DWORD PTR [rbp-0x44]
  4eb38f:	mov    edx,DWORD PTR [rbp-0x60]
  4eb392:	mov    ecx,edx
  4eb394:	sub    ecx,eax
  4eb396:	mov    eax,ecx
  4eb398:	mov    DWORD PTR [rbp-0x70],eax
  4eb39b:	movzx  eax,WORD PTR [rbp-0x706]
  4eb3a2:	movsx  edx,ax
  4eb3a5:	mov    eax,DWORD PTR [rbp-0x70]
  4eb3a8:	cmp    edx,eax
  4eb3aa:	cmovle eax,edx
  4eb3ad:	mov    DWORD PTR [rbp-0x70],eax
  4eb3b0:	mov    DWORD PTR [rbp-0x74],0x0
  4eb3b7:	mov    rax,QWORD PTR [rbp-0x798]
  4eb3be:	lea    rbx,[rax+0x3a8]
  4eb3c5:	lea    rdx,[rbp-0x74]
  4eb3c9:	lea    rax,[rbp-0x790]
  4eb3d0:	mov    rcx,rdx
  4eb3d3:	mov    edx,0x2
  4eb3d8:	mov    rsi,rax
  4eb3db:	mov    rdi,rbx
  4eb3de:	call   0x76205e
  4eb3e3:	mov    DWORD PTR [rbp-0x38],eax
  4eb3e6:	mov    eax,DWORD PTR [rbp-0x70]
  4eb3e9:	cmp    eax,DWORD PTR [rbp-0x38]
  4eb3ec:	jge    0x4eb3f3
  4eb3ee:	mov    eax,DWORD PTR [rbp-0x70]
  4eb3f1:	jmp    0x4eb3f6
  4eb3f3:	mov    eax,DWORD PTR [rbp-0x38]
  4eb3f6:	mov    DWORD PTR [rbp-0x70],eax
  4eb3f9:	mov    rax,QWORD PTR [rbp-0x58]
  4eb3fd:	add    rax,0x1c0
  4eb403:	mov    esi,0x17
  4eb408:	mov    rdi,rax
  4eb40b:	call   0x4d483a
  4eb410:	mov    DWORD PTR [rbp-0x34],eax
  4eb413:	mov    rax,QWORD PTR [rbp-0x798]
  4eb41a:	add    rax,0x3a8
  4eb420:	mov    rdi,rax
  4eb423:	call   0x4d4972
  4eb428:	mov    DWORD PTR [rbp-0x30],eax
  4eb42b:	mov    DWORD PTR [rbp-0x2c],0x7fffffff
  4eb432:	movzx  eax,WORD PTR [rbp-0x2c4]
  4eb439:	test   ax,ax
  4eb43c:	jle    0x4eb46b
  4eb43e:	mov    eax,DWORD PTR [rbp-0x30]
  4eb441:	mov    edx,DWORD PTR [rbp-0x34]
  4eb444:	mov    ecx,edx
  4eb446:	sub    ecx,eax
  4eb448:	mov    eax,ecx
  4eb44a:	movzx  edx,WORD PTR [rbp-0x2c4]
  4eb451:	movsx  edx,dx
  4eb454:	mov    DWORD PTR [rbp-0x7b4],edx
  4eb45a:	mov    edx,eax
  4eb45c:	sar    edx,0x1f
  4eb45f:	idiv   DWORD PTR [rbp-0x7b4]
  4eb465:	sub    eax,0x1
  4eb468:	mov    DWORD PTR [rbp-0x2c],eax
  4eb46b:	mov    eax,DWORD PTR [rbp-0x70]
  4eb46e:	cmp    eax,DWORD PTR [rbp-0x2c]
  4eb471:	jge    0x4eb478
  4eb473:	mov    eax,DWORD PTR [rbp-0x70]
  4eb476:	jmp    0x4eb47b
  4eb478:	mov    eax,DWORD PTR [rbp-0x2c]
  4eb47b:	mov    DWORD PTR [rbp-0x70],eax
  4eb47e:	mov    eax,DWORD PTR [rbp-0x70]
  4eb481:	test   eax,eax
  4eb483:	jg     0x4eb4a9
  4eb485:	mov    eax,DWORD PTR [rbp-0x44]
  4eb488:	mov    edx,DWORD PTR [rbp-0x60]
  4eb48b:	mov    ecx,edx
  4eb48d:	sub    ecx,eax
  4eb48f:	mov    eax,ecx
  4eb491:	mov    DWORD PTR [rbp-0x70],eax
  4eb494:	movzx  eax,WORD PTR [rbp-0x706]
  4eb49b:	movsx  edx,ax
  4eb49e:	mov    eax,DWORD PTR [rbp-0x70]
  4eb4a1:	cmp    edx,eax
  4eb4a3:	cmovle eax,edx
  4eb4a6:	mov    DWORD PTR [rbp-0x70],eax
  4eb4a9:	mov    eax,DWORD PTR [rbp-0x70]
  4eb4ac:	mov    WORD PTR [rbp-0x6fa],ax
  4eb4b3:	mov    DWORD PTR [rbp-0x6c],0x1
  4eb4ba:	lea    rdx,[rbp-0x70]
  4eb4be:	lea    rax,[rbp-0x6c]
  4eb4c2:	mov    rsi,rdx
  4eb4c5:	mov    rdi,rax
  4eb4c8:	call   0x4a2a40
  4eb4cd:	mov    eax,DWORD PTR [rax]
  4eb4cf:	mov    DWORD PTR [rbp-0x70],eax
  4eb4d2:	mov    eax,DWORD PTR [rbp-0x70]
  4eb4d5:	add    DWORD PTR [rbp-0x44],eax
  4eb4d8:	mov    eax,DWORD PTR [rbp-0x220]
  4eb4de:	mov    r12d,eax
  4eb4e1:	call   0xc52276
  4eb4e6:	lea    rdx,[rbp-0x790]
  4eb4ed:	mov    rbx,QWORD PTR [rbp-0x798]
  4eb4f4:	mov    rcx,rdx
  4eb4f7:	mov    edx,r12d
  4eb4fa:	mov    rsi,rbx
  4eb4fd:	mov    rdi,rax
  4eb500:	call   0xc518d0
  4eb505:	lea    rax,[rbp-0x790]
  4eb50c:	mov    edx,0x0
  4eb511:	mov    rsi,rax
  4eb514:	mov    rax,QWORD PTR [rip+0x19a2fad]        # 0x1e8e4c8
  4eb51b:	lea    rdi,[rax+0x12aa00]
  4eb522:	call   0x7788f8
  4eb527:	mov    DWORD PTR [rbp-0x40],eax
  4eb52a:	cmp    DWORD PTR [rbp-0x40],0x0
  4eb52e:	je     0x4eba4c
  4eb534:	mov    eax,DWORD PTR [rbp-0x40]
  4eb537:	mov    DWORD PTR [rbp-0x64],eax
  4eb53a:	mov    rax,QWORD PTR [rip+0x19a2f87]        # 0x1e8e4c8
  4eb541:	mov    rax,QWORD PTR [rax+0x12a9f8]
  4eb548:	mov    edx,DWORD PTR [rbp-0x40]
  4eb54b:	mov    esi,edx
  4eb54d:	mov    rdi,rax
  4eb550:	call   0x4f3e80
  4eb555:	mov    QWORD PTR [rbp-0x28],rax
  4eb559:	cmp    QWORD PTR [rbp-0x28],0x0
  4eb55e:	je     0x4eba4c
  4eb564:	cmp    DWORD PTR [rbp-0x50],0x0
  4eb568:	jle    0x4eb599
  4eb56a:	mov    rax,QWORD PTR [rbp-0x28]
  4eb56e:	mov    edx,0x1
  4eb573:	mov    esi,0x100
  4eb578:	mov    rdi,rax
  4eb57b:	call   0x74cee6
  4eb580:	mov    rax,QWORD PTR [rip+0x19a2f41]        # 0x1e8e4c8
  4eb587:	mov    eax,DWORD PTR [rax+0x24]
  4eb58a:	mov    edx,eax
  4eb58c:	add    edx,DWORD PTR [rbp-0x50]
  4eb58f:	mov    rax,QWORD PTR [rbp-0x28]
  4eb593:	mov    DWORD PTR [rax+0x550],edx
  4eb599:	mov    rax,QWORD PTR [rbp-0x28]
  4eb59d:	mov    rdi,rax
  4eb5a0:	call   0x74d0b6
  4eb5a5:	mov    rcx,rax
  4eb5a8:	lea    rax,[rbp-0xa0]
  4eb5af:	mov    edx,0x20
  4eb5b4:	mov    rsi,rcx
  4eb5b7:	mov    rdi,rax
  4eb5ba:	call   0x44b008
  4eb5bf:	mov    BYTE PTR [rbp-0x81],0x0
  4eb5c6:	cmp    DWORD PTR [rbp-0x4c],0x2
  4eb5ca:	sete   al
  4eb5cd:	movzx  edx,al
  4eb5d0:	mov    rax,QWORD PTR [rbp-0x28]
  4eb5d4:	mov    esi,0x2
  4eb5d9:	mov    rdi,rax
  4eb5dc:	call   0x74cee6
  4eb5e1:	mov    rax,QWORD PTR [rbp-0x28]
  4eb5e5:	mov    esi,0x4
  4eb5ea:	mov    rdi,rax
  4eb5ed:	call   0x4b9f1c
  4eb5f2:	test   eax,eax
  4eb5f4:	sete   al
  4eb5f7:	test   al,al
  4eb5f9:	je     0x4eb616
  4eb5fb:	cmp    DWORD PTR [rbp-0x4c],0x3
  4eb5ff:	sete   al
  4eb602:	movzx  edx,al
  4eb605:	mov    rax,QWORD PTR [rbp-0x28]
  4eb609:	mov    esi,0x4
  4eb60e:	mov    rdi,rax
  4eb611:	call   0x74cee6
  4eb616:	cmp    DWORD PTR [rbp-0x4c],0x4
  4eb61a:	sete   al
  4eb61d:	movzx  edx,al
  4eb620:	mov    rax,QWORD PTR [rbp-0x28]
  4eb624:	mov    esi,0x8
  4eb629:	mov    rdi,rax
  4eb62c:	call   0x74cee6
  4eb631:	mov    rax,QWORD PTR [rbp-0x28]
  4eb635:	mov    edx,0x1
  4eb63a:	mov    esi,0x2000
  4eb63f:	mov    rdi,rax
  4eb642:	call   0x74cee6
  4eb647:	cmp    DWORD PTR [rbp-0x4c],0x5
  4eb64b:	sete   al
  4eb64e:	movzx  edx,al
  4eb651:	mov    rax,QWORD PTR [rbp-0x28]
  4eb655:	mov    esi,0x800
  4eb65a:	mov    rdi,rax
  4eb65d:	call   0x74cee6
  4eb662:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb669:	mov    eax,DWORD PTR [rax+0x30]
  4eb66c:	mov    edx,eax
  4eb66e:	mov    rax,QWORD PTR [rbp-0x28]
  4eb672:	mov    BYTE PTR [rax+0x580],dl
  4eb678:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb67f:	mov    eax,DWORD PTR [rax+0x34]
  4eb682:	mov    edx,eax
  4eb684:	mov    rax,QWORD PTR [rbp-0x28]
  4eb688:	mov    WORD PTR [rax+0xaa],dx
  4eb68f:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb696:	mov    eax,DWORD PTR [rax+0x40]
  4eb699:	test   eax,eax
  4eb69b:	jle    0x4eb6b1
  4eb69d:	mov    rax,QWORD PTR [rbp-0x7a0]
  4eb6a4:	mov    eax,DWORD PTR [rax+0x40]
  4eb6a7:	mov    edx,eax
  4eb6a9:	mov    rax,QWORD PTR [rbp-0x28]
  4eb6ad:	mov    WORD PTR [rax+0x74],dx
  4eb6b1:	call   0xc8d948
  4eb6b6:	mov    rbx,QWORD PTR [rbp-0x28]
  4eb6ba:	mov    rcx,QWORD PTR [rbp-0x798]
  4eb6c1:	mov    rdx,QWORD PTR [rbp-0x7a8]
  4eb6c8:	mov    DWORD PTR [rsp+0x8],0x0
  4eb6d0:	mov    QWORD PTR [rsp],0x0
  4eb6d8:	mov    r9,rbx
  4eb6db:	mov    r8d,0xffffffff
  4eb6e1:	mov    esi,0x0
  4eb6e6:	mov    rdi,rax
  4eb6e9:	call   0xc8da2a
  4eb6ee:	mov    rax,QWORD PTR [rbp-0x798]
  4eb6f5:	lea    rbx,[rax+0x3a8]
  4eb6fc:	mov    eax,DWORD PTR [rbp-0x40]
  4eb6ff:	mov    r9d,0x0
  4eb705:	mov    r8d,0xffffffff
  4eb70b:	mov    ecx,0xffffffff
  4eb710:	mov    edx,0x2
  4eb715:	mov    esi,eax
  4eb717:	mov    rdi,rbx
  4eb71a:	call   0x762d5e
  4eb71f:	test   eax,eax
  4eb721:	setle  al
  4eb724:	test   al,al
  4eb726:	je     0x4eb9b4
  4eb72c:	mov    rax,QWORD PTR [rbp-0x798]
  4eb733:	lea    rbx,[rax+0x3a8]
  4eb73a:	mov    eax,DWORD PTR [rbp-0x40]
  4eb73d:	mov    r9d,0x0
  4eb743:	mov    r8d,0xffffffff
  4eb749:	mov    ecx,0xffffffff
  4eb74e:	mov    edx,0x0
  4eb753:	mov    esi,eax
  4eb755:	mov    rdi,rbx
  4eb758:	call   0x762d5e
  4eb75d:	test   eax,eax
  4eb75f:	setle  al
  4eb762:	test   al,al
  4eb764:	je     0x4eb915
  4eb76a:	movzx  eax,BYTE PTR [rbp-0x45]
  4eb76e:	xor    eax,0x1
  4eb771:	test   al,al
  4eb773:	je     0x4eb79c
  4eb775:	mov    eax,DWORD PTR [rbp-0x40]
  4eb778:	mov    edx,0x0
  4eb77d:	mov    esi,eax
  4eb77f:	mov    rax,QWORD PTR [rip+0x19a2d42]        # 0x1e8e4c8
  4eb786:	lea    rdi,[rax+0x12aa00]
  4eb78d:	call   0x779e18
  4eb792:	mov    ebx,0x0
  4eb797:	jmp    0x4eba75
  4eb79c:	mov    rax,QWORD PTR [rbp-0x58]
  4eb7a0:	mov    esi,DWORD PTR [rax+0x90]
  4eb7a6:	mov    rax,QWORD PTR [rbp-0x58]
  4eb7aa:	mov    ebx,DWORD PTR [rax+0x8c]
  4eb7b0:	mov    rax,QWORD PTR [rbp-0x58]
  4eb7b4:	mov    ecx,DWORD PTR [rax+0x84]
  4eb7ba:	mov    rax,QWORD PTR [rbp-0x58]
  4eb7be:	mov    r8d,DWORD PTR [rax+0x80]
  4eb7c5:	mov    rax,QWORD PTR [rbp-0x58]
  4eb7c9:	mov    edi,DWORD PTR [rax+0x7c]
  4eb7cc:	mov    rax,QWORD PTR [rbp-0x58]
  4eb7d0:	mov    edx,DWORD PTR [rax+0x74]
  4eb7d3:	mov    eax,DWORD PTR [rbp-0x40]
  4eb7d6:	mov    DWORD PTR [rsp+0x10],esi
  4eb7da:	mov    DWORD PTR [rsp+0x8],ebx
  4eb7de:	mov    DWORD PTR [rsp],ecx
  4eb7e1:	mov    r9d,r8d
  4eb7e4:	mov    r8d,edi
  4eb7e7:	mov    ecx,edx
  4eb7e9:	mov    edx,eax
  4eb7eb:	mov    esi,0x0
  4eb7f0:	mov    rax,QWORD PTR [rip+0x19a2cd1]        # 0x1e8e4c8
  4eb7f7:	lea    rdi,[rax+0x12aa00]
  4eb7fe:	call   0x77ac86
  4eb803:	test   eax,eax
  4eb805:	setle  al
  4eb808:	test   al,al
  4eb80a:	je     0x4eb873
  4eb80c:	call   0xc8d948
  4eb811:	mov    rcx,QWORD PTR [rbp-0x28]
  4eb815:	mov    rdx,QWORD PTR [rbp-0x798]
  4eb81c:	mov    DWORD PTR [rsp+0x8],0x0
  4eb824:	mov    QWORD PTR [rsp],0x0
  4eb82c:	mov    r9,rcx
  4eb82f:	mov    r8d,0xffffffff
  4eb835:	mov    rcx,rdx
  4eb838:	lea    rdx,[rip+0xe78858]        # 0x1364097
  4eb83f:	mov    esi,0x1
  4eb844:	mov    rdi,rax
  4eb847:	call   0xc8da2a
  4eb84c:	mov    eax,DWORD PTR [rbp-0x40]
  4eb84f:	mov    edx,0x0
  4eb854:	mov    esi,eax
  4eb856:	mov    rax,QWORD PTR [rip+0x19a2c6b]        # 0x1e8e4c8
  4eb85d:	lea    rdi,[rax+0x12aa00]
  4eb864:	call   0x779e18
  4eb869:	mov    ebx,0x0
  4eb86e:	jmp    0x4eba75
  4eb873:	call   0xc8d948
  4eb878:	mov    rcx,QWORD PTR [rbp-0x28]
  4eb87c:	mov    rdx,QWORD PTR [rbp-0x798]
  4eb883:	mov    DWORD PTR [rsp+0x8],0x0
  4eb88b:	mov    QWORD PTR [rsp],0x0
  4eb893:	mov    r9,rcx
  4eb896:	mov    r8d,0xffffffff
  4eb89c:	mov    rcx,rdx
  4eb89f:	lea    rdx,[rip+0xe78803]        # 0x13640a9
  4eb8a6:	mov    esi,0x3
  4eb8ab:	mov    rdi,rax
  4eb8ae:	call   0xc8da2a
  4eb8b3:	mov    rax,QWORD PTR [rbp-0x798]
  4eb8ba:	mov    rdi,rax
  4eb8bd:	call   0x4dcef4
  4eb8c2:	mov    ecx,eax
  4eb8c4:	mov    eax,DWORD PTR [rip+0x1caa5e6]        # 0x2195eb0
  4eb8ca:	mov    edx,DWORD PTR [rbp-0x64]
  4eb8cd:	mov    r8d,ecx
  4eb8d0:	mov    ecx,edx
  4eb8d2:	lea    rdx,[rip+0xe782c7]        # 0x1363ba0
  4eb8d9:	lea    rsi,[rip+0xe787de]        # 0x13640be
  4eb8e0:	mov    edi,eax
  4eb8e2:	mov    eax,0x0
  4eb8e7:	call   0x7edc15
  4eb8ec:	mov    rax,QWORD PTR [rip+0x19a2bd5]        # 0x1e8e4c8
  4eb8f3:	mov    rax,QWORD PTR [rax+0x12a9f8]
  4eb8fa:	mov    edx,DWORD PTR [rbp-0x40]
  4eb8fd:	mov    esi,edx
  4eb8ff:	mov    rdi,rax
  4eb902:	call   0x4f3e80
  4eb907:	mov    QWORD PTR [rbp-0x28],rax
  4eb90b:	mov    ebx,0x1
  4eb910:	jmp    0x4eba75
  4eb915:	mov    rax,QWORD PTR [rbp-0x798]
  4eb91c:	mov    rdi,rax
  4eb91f:	call   0x4dcef4
  4eb924:	mov    ecx,eax
  4eb926:	mov    eax,DWORD PTR [rip+0x1caa584]        # 0x2195eb0
  4eb92c:	mov    edx,DWORD PTR [rbp-0x64]
  4eb92f:	mov    r8d,ecx
  4eb932:	mov    ecx,edx
  4eb934:	lea    rdx,[rip+0xe78265]        # 0x1363ba0
  4eb93b:	lea    rsi,[rip+0xe7877c]        # 0x13640be
  4eb942:	mov    edi,eax
  4eb944:	mov    eax,0x0
  4eb949:	call   0x7edc15
  4eb94e:	mov    rax,QWORD PTR [rip+0x19a2b73]        # 0x1e8e4c8
  4eb955:	mov    rax,QWORD PTR [rax+0x12a9f8]
  4eb95c:	mov    edx,DWORD PTR [rbp-0x40]
  4eb95f:	mov    esi,edx
  4eb961:	mov    rdi,rax
  4eb964:	call   0x4f3e80
  4eb969:	mov    QWORD PTR [rbp-0x28],rax
  4eb96d:	mov    eax,DWORD PTR [rbp-0x44]
  4eb970:	cmp    eax,DWORD PTR [rbp-0x60]
  4eb973:	jne    0x4eba4c
  4eb979:	mov    rax,QWORD PTR [rbp-0x798]
  4eb980:	mov    eax,DWORD PTR [rax+0x2fc]
  4eb986:	lea    rdx,[rbp-0xa0]
  4eb98d:	mov    rcx,rdx
  4eb990:	mov    edx,0x4
  4eb995:	mov    esi,eax
  4eb997:	mov    rax,QWORD PTR [rip+0x19a104a]        # 0x1e8c9e8
  4eb99e:	lea    rdi,[rax+0x2950]
  4eb9a5:	call   0x64e25a
  4eb9aa:	mov    ebx,0x2
  4eb9af:	jmp    0x4eba75
  4eb9b4:	mov    rax,QWORD PTR [rbp-0x798]
  4eb9bb:	mov    rdi,rax
  4eb9be:	call   0x4dcef4
  4eb9c3:	mov    ecx,eax
  4eb9c5:	mov    eax,DWORD PTR [rip+0x1caa4e5]        # 0x2195eb0
  4eb9cb:	mov    edx,DWORD PTR [rbp-0x64]
  4eb9ce:	mov    r8d,ecx
  4eb9d1:	mov    ecx,edx
  4eb9d3:	lea    rdx,[rip+0xe781c6]        # 0x1363ba0
  4eb9da:	lea    rsi,[rip+0xe786dd]        # 0x13640be
  4eb9e1:	mov    edi,eax
  4eb9e3:	mov    eax,0x0
  4eb9e8:	call   0x7edc15
  4eb9ed:	mov    rax,QWORD PTR [rip+0x19a2ad4]        # 0x1e8e4c8
  4eb9f4:	mov    rax,QWORD PTR [rax+0x12a9f8]
  4eb9fb:	mov    edx,DWORD PTR [rbp-0x40]
  4eb9fe:	mov    esi,edx
  4eba00:	mov    rdi,rax
  4eba03:	call   0x4f3e80
  4eba08:	mov    QWORD PTR [rbp-0x28],rax
  4eba0c:	mov    eax,DWORD PTR [rbp-0x44]
  4eba0f:	cmp    eax,DWORD PTR [rbp-0x60]
  4eba12:	jne    0x4eba4c
  4eba14:	mov    rax,QWORD PTR [rbp-0x798]
  4eba1b:	mov    eax,DWORD PTR [rax+0x2fc]
  4eba21:	lea    rdx,[rbp-0xa0]
  4eba28:	mov    rcx,rdx
  4eba2b:	mov    edx,0x4
  4eba30:	mov    esi,eax
  4eba32:	mov    rax,QWORD PTR [rip+0x19a0faf]        # 0x1e8c9e8
  4eba39:	lea    rdi,[rax+0x2950]
  4eba40:	call   0x64e25a
  4eba45:	mov    ebx,0x2
  4eba4a:	jmp    0x4eba75
  4eba4c:	mov    ebx,0x3
  4eba51:	jmp    0x4eba75
  4eba53:	mov    ebx,edx
  4eba55:	mov    r12,rax
  4eba58:	lea    rax,[rbp-0x790]
  4eba5f:	mov    rdi,rax
  4eba62:	call   0x74ace6
  4eba67:	mov    rax,r12
  4eba6a:	movsxd rdx,ebx
  4eba6d:	mov    rdi,rax
  4eba70:	call   0x44b828
  4eba75:	lea    rax,[rbp-0x790]
  4eba7c:	mov    rdi,rax
  4eba7f:	call   0x74ace6
  4eba84:	cmp    ebx,0x1
  4eba87:	je     0x4ebaa3
  4eba89:	cmp    ebx,0x2
  4eba8c:	je     0x4ebab6
  4eba8e:	test   ebx,ebx
  4eba90:	je     0x4ebac9
  4eba92:	mov    eax,DWORD PTR [rbp-0x44]
  4eba95:	cmp    eax,DWORD PTR [rbp-0x60]
  4eba98:	setl   al
  4eba9b:	test   al,al
  4eba9d:	jne    0x4eaf1c
  4ebaa3:	mov    rax,QWORD PTR [rbp-0x7b0]
  4ebaaa:	mov    edx,DWORD PTR [rbp-0x64]
  4ebaad:	mov    DWORD PTR [rax],edx
  4ebaaf:	mov    eax,0x2
  4ebab4:	jmp    0x4ebada
  4ebab6:	mov    rax,QWORD PTR [rbp-0x7b0]
  4ebabd:	mov    edx,DWORD PTR [rbp-0x64]
  4ebac0:	mov    DWORD PTR [rax],edx
  4ebac2:	mov    eax,0x1
  4ebac7:	jmp    0x4ebada
  4ebac9:	mov    rax,QWORD PTR [rbp-0x7b0]
  4ebad0:	mov    edx,DWORD PTR [rbp-0x64]
  4ebad3:	mov    DWORD PTR [rax],edx
  4ebad5:	mov    eax,0x0
  4ebada:	add    rsp,0x7c8
  4ebae1:	pop    rbx
  4ebae2:	pop    r12
  4ebae4:	pop    r13
  4ebae6:	leave
  4ebae7:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-4f4954.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000004f4954 <.data+0xf4954>:
  4f4954:	push   rbp
  4f4955:	mov    rbp,rsp
  4f4958:	sub    rsp,0x10
  4f495c:	mov    QWORD PTR [rbp-0x8],rdi
  4f4960:	mov    QWORD PTR [rbp-0x10],rsi
  4f4964:	mov    rax,QWORD PTR [rbp-0x8]
  4f4968:	mov    rdi,rax
  4f496b:	call   0x4f4a28
  4f4970:	mov    rcx,rax
  4f4973:	mov    rdx,QWORD PTR [rbp-0x10]
  4f4977:	mov    rax,QWORD PTR [rbp-0x8]
  4f497b:	mov    rsi,rcx
  4f497e:	mov    rdi,rax
  4f4981:	call   0x4f731c
  4f4986:	leave
  4f4987:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-51f644.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000051f644 <.data+0x11f644>:
  51f644:	push   rbp
  51f645:	mov    rbp,rsp
  51f648:	push   rbx
  51f649:	sub    rsp,0x38
  51f64d:	mov    QWORD PTR [rbp-0x38],rdi
  51f651:	mov    DWORD PTR [rbp-0x24],0x4a
  51f658:	mov    rax,QWORD PTR [rbp-0x38]
  51f65c:	mov    edx,0x4a
  51f661:	mov    esi,0x0
  51f666:	mov    rdi,rax
  51f669:	call   0x44b268
  51f66e:	mov    edx,DWORD PTR [rbp-0x24]
  51f671:	mov    rax,QWORD PTR [rbp-0x38]
  51f675:	mov    esi,edx
  51f677:	mov    rdi,rax
  51f67a:	call   0x5230e0
  51f67f:	mov    DWORD PTR [rbp-0x24],eax
  51f682:	mov    edx,DWORD PTR [rbp-0x24]
  51f685:	mov    rax,QWORD PTR [rbp-0x38]
  51f689:	mov    esi,edx
  51f68b:	mov    rdi,rax
  51f68e:	call   0x524382
  51f693:	mov    DWORD PTR [rbp-0x24],eax
  51f696:	mov    edx,DWORD PTR [rbp-0x24]
  51f699:	mov    rax,QWORD PTR [rbp-0x38]
  51f69d:	mov    esi,edx
  51f69f:	mov    rdi,rax
  51f6a2:	call   0x5258d4
  51f6a7:	mov    DWORD PTR [rbp-0x24],eax
  51f6aa:	mov    edx,DWORD PTR [rbp-0x24]
  51f6ad:	mov    rax,QWORD PTR [rbp-0x38]
  51f6b1:	mov    esi,edx
  51f6b3:	mov    rdi,rax
  51f6b6:	call   0x525a16
  51f6bb:	mov    DWORD PTR [rbp-0x24],eax
  51f6be:	mov    edx,DWORD PTR [rbp-0x24]
  51f6c1:	mov    rax,QWORD PTR [rbp-0x38]
  51f6c5:	mov    esi,edx
  51f6c7:	mov    rdi,rax
  51f6ca:	call   0x523faa
  51f6cf:	mov    DWORD PTR [rbp-0x24],eax
  51f6d2:	mov    edx,DWORD PTR [rbp-0x24]
  51f6d5:	mov    rax,QWORD PTR [rbp-0x38]
  51f6d9:	mov    esi,edx
  51f6db:	mov    rdi,rax
  51f6de:	call   0x525b0c
  51f6e3:	mov    DWORD PTR [rbp-0x24],eax
  51f6e6:	mov    edx,DWORD PTR [rbp-0x24]
  51f6e9:	mov    rax,QWORD PTR [rbp-0x38]
  51f6ed:	mov    esi,edx
  51f6ef:	mov    rdi,rax
  51f6f2:	call   0x525c1a
  51f6f7:	mov    DWORD PTR [rbp-0x24],eax
  51f6fa:	mov    edx,DWORD PTR [rbp-0x24]
  51f6fd:	mov    rax,QWORD PTR [rbp-0x38]
  51f701:	mov    esi,edx
  51f703:	mov    rdi,rax
  51f706:	call   0x525d0e
  51f70b:	mov    DWORD PTR [rbp-0x24],eax
  51f70e:	mov    edx,DWORD PTR [rbp-0x24]
  51f711:	mov    rax,QWORD PTR [rbp-0x38]
  51f715:	mov    esi,edx
  51f717:	mov    rdi,rax
  51f71a:	call   0x525f12
  51f71f:	mov    DWORD PTR [rbp-0x24],eax
  51f722:	mov    edx,DWORD PTR [rbp-0x24]
  51f725:	mov    rax,QWORD PTR [rbp-0x38]
  51f729:	mov    esi,edx
  51f72b:	mov    rdi,rax
  51f72e:	call   0x52470c
  51f733:	mov    DWORD PTR [rbp-0x24],eax
  51f736:	mov    edx,DWORD PTR [rbp-0x24]
  51f739:	mov    rax,QWORD PTR [rbp-0x38]
  51f73d:	mov    esi,edx
  51f73f:	mov    rdi,rax
  51f742:	call   0x524800
  51f747:	mov    DWORD PTR [rbp-0x24],eax
  51f74a:	mov    rax,QWORD PTR [rbp-0x38]
  51f74e:	mov    rax,QWORD PTR [rax+0x40010]
  51f755:	add    rax,0x90be8
  51f75b:	mov    ecx,0x0
  51f760:	mov    edx,0x0
  51f765:	mov    esi,0x1
  51f76a:	mov    rdi,rax
  51f76d:	call   0xa84322
  51f772:	mov    rax,QWORD PTR [rbp-0x38]
  51f776:	mov    rbx,QWORD PTR [rax+0x40010]
  51f77d:	call   0x4ba494
  51f782:	mov    rsi,rbx
  51f785:	mov    rdi,rax
  51f788:	call   0xda64d0
  51f78d:	mov    rax,QWORD PTR [rbp-0x38]
  51f791:	mov    QWORD PTR [rbp-0x20],rax
  51f795:	mov    rax,QWORD PTR [rbp-0x20]
  51f799:	mov    edx,DWORD PTR [rbp-0x24]
  51f79c:	mov    DWORD PTR [rax],edx
  51f79e:	mov    rax,QWORD PTR [rbp-0x20]
  51f7a2:	mov    WORD PTR [rax+0x8],0x8
  51f7a8:	mov    rax,QWORD PTR [rbp-0x20]
  51f7ac:	mov    edx,DWORD PTR [rax]
  51f7ae:	mov    eax,0x0
  51f7b3:	add    rax,0x8
  51f7b7:	mov    ecx,edx
  51f7b9:	sub    ecx,eax
  51f7bb:	mov    eax,ecx
  51f7bd:	mov    rdx,QWORD PTR [rbp-0x20]
  51f7c1:	lea    rcx,[rdx+0x8]
  51f7c5:	mov    edx,eax
  51f7c7:	mov    rsi,rcx
  51f7ca:	mov    edi,0x0
  51f7cf:	call   0xf54127
  51f7d4:	mov    rdx,QWORD PTR [rbp-0x20]
  51f7d8:	mov    DWORD PTR [rdx+0x4],eax
  51f7db:	mov    rax,QWORD PTR [rip+0x196ece6]        # 0x1e8e4c8
  51f7e2:	mov    eax,DWORD PTR [rax+0x1c]
  51f7e5:	mov    edx,eax
  51f7e7:	mov    rax,QWORD PTR [rbp-0x38]
  51f7eb:	mov    DWORD PTR [rax+0x40008],edx
  51f7f1:	mov    rax,QWORD PTR [rbp-0x38]
  51f7f5:	mov    edx,DWORD PTR [rax+0x40008]
  51f7fb:	mov    rax,QWORD PTR [rip+0x196ecc6]        # 0x1e8e4c8
  51f802:	mov    DWORD PTR [rax+0x12ef00],edx
  51f808:	mov    rdx,QWORD PTR [rbp-0x20]
  51f80c:	mov    rax,QWORD PTR [rbp-0x20]
  51f810:	mov    eax,DWORD PTR [rax+0xa]
  51f813:	cdqe
  51f815:	lea    rax,[rdx+rax*1]
  51f819:	mov    QWORD PTR [rbp-0x18],rax
  51f81d:	cmp    QWORD PTR [rbp-0x18],0x0
  51f822:	je     0x51f863
  51f824:	mov    rax,QWORD PTR [rbp-0x20]
  51f828:	mov    ebx,DWORD PTR [rax]
  51f82a:	mov    rax,QWORD PTR [rbp-0x20]
  51f82e:	mov    ecx,DWORD PTR [rax+0x4]
  51f831:	mov    rax,QWORD PTR [rbp-0x18]
  51f835:	lea    rdx,[rax+0x4]
  51f839:	mov    rax,QWORD PTR [rbp-0x18]
  51f83d:	add    rax,0x46
  51f841:	mov    r9d,ebx
  51f844:	mov    r8d,ecx
  51f847:	mov    rcx,rdx
  51f84a:	mov    rdx,rax
  51f84d:	lea    rsi,[rip+0xe4c4fc]        # 0x136bd50
  51f854:	mov    edi,0x6
  51f859:	mov    eax,0x0
  51f85e:	call   0xf6029c
  51f863:	mov    eax,0x1
  51f868:	add    rsp,0x38
  51f86c:	pop    rbx
  51f86d:	leave
  51f86e:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-51f870.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000051f870 <.data+0x11f870>:
  51f870:	push   rbp
  51f871:	mov    rbp,rsp
  51f874:	push   rbx
  51f875:	sub    rsp,0x168
  51f87c:	mov    QWORD PTR [rbp-0x138],rdi
  51f883:	mov    QWORD PTR [rbp-0x140],rsi
  51f88a:	mov    QWORD PTR [rbp-0x148],rdx
  51f891:	cmp    QWORD PTR [rbp-0x140],0x0
  51f899:	je     0x51f8a8
  51f89b:	mov    rax,QWORD PTR [rbp-0x148]
  51f8a2:	mov    eax,DWORD PTR [rax]
  51f8a4:	test   eax,eax
  51f8a6:	je     0x51f8e5
  51f8a8:	mov    rax,QWORD PTR [rbp-0x148]
  51f8af:	mov    edx,DWORD PTR [rax]
  51f8b1:	mov    rax,QWORD PTR [rbp-0x140]
  51f8b8:	mov    r8d,edx
  51f8bb:	mov    rcx,rax
  51f8be:	lea    rdx,[rip+0xe4df7b]        # 0x136d840
  51f8c5:	lea    rsi,[rip+0xe4c4c4]        # 0x136bd90
  51f8cc:	mov    edi,0x6
  51f8d1:	mov    eax,0x0
  51f8d6:	call   0xf6029c
  51f8db:	mov    eax,0xffffffff
  51f8e0:	jmp    0x520d74
  51f8e5:	mov    rax,QWORD PTR [rbp-0x138]
  51f8ec:	mov    rax,QWORD PTR [rax+0x40010]
  51f8f3:	mov    edx,DWORD PTR [rax+0x178]
  51f8f9:	mov    rax,QWORD PTR [rip+0x196ebc8]        # 0x1e8e4c8
  51f900:	mov    rax,QWORD PTR [rax+0x12a9e8]
  51f907:	mov    esi,edx
  51f909:	mov    rdi,rax
  51f90c:	call   0x4bb42e
  51f911:	mov    QWORD PTR [rbp-0x58],rax
  51f915:	mov    rax,QWORD PTR [rbp-0x140]
  51f91c:	mov    QWORD PTR [rbp-0x50],rax
  51f920:	mov    rdx,QWORD PTR [rbp-0x50]
  51f924:	mov    rax,QWORD PTR [rbp-0x50]
  51f928:	mov    eax,DWORD PTR [rax+0xa]
  51f92b:	cdqe
  51f92d:	lea    rax,[rdx+rax*1]
  51f931:	mov    QWORD PTR [rbp-0x48],rax
  51f935:	mov    rax,QWORD PTR [rbp-0x48]
  51f939:	movzx  eax,WORD PTR [rax+0xb2]
  51f940:	cwde
  51f941:	mov    DWORD PTR [rbp-0x40],eax
  51f944:	mov    rax,QWORD PTR [rbp-0x48]
  51f948:	movzx  eax,WORD PTR [rax+0xb4]
  51f94f:	cwde
  51f950:	mov    DWORD PTR [rbp-0x3c],eax
  51f953:	mov    rax,QWORD PTR [rbp-0x50]
  51f957:	mov    ebx,DWORD PTR [rax]
  51f959:	mov    rax,QWORD PTR [rbp-0x50]
  51f95d:	mov    ecx,DWORD PTR [rax+0x4]
  51f960:	mov    rax,QWORD PTR [rbp-0x48]
  51f964:	lea    rdx,[rax+0x4]
  51f968:	mov    rax,QWORD PTR [rbp-0x48]
  51f96c:	add    rax,0x46
  51f970:	mov    r9d,ebx
  51f973:	mov    r8d,ecx
  51f976:	mov    rcx,rdx
  51f979:	mov    rdx,rax
  51f97c:	lea    rsi,[rip+0xe4c43d]        # 0x136bdc0
  51f983:	mov    edi,0x6
  51f988:	mov    eax,0x0
  51f98d:	call   0xf6029c
  51f992:	mov    rax,QWORD PTR [rbp-0x48]
  51f996:	movzx  eax,BYTE PTR [rax+0x24]
  51f99a:	movsx  eax,al
  51f99d:	cmp    eax,0x1
  51f9a0:	je     0x51f9f0
  51f9a2:	cmp    eax,0x1
  51f9a5:	jg     0x51f9b0
  51f9a7:	test   eax,eax
  51f9a9:	je     0x51f9c3
  51f9ab:	jmp    0x51fa71
  51f9b0:	cmp    eax,0x2
  51f9b3:	je     0x51fa1d
  51f9b5:	cmp    eax,0x3
  51f9b8:	je     0x51fa47
  51f9be:	jmp    0x51fa71
  51f9c3:	mov    rax,QWORD PTR [rip+0x196d7f6]        # 0x1e8d1c0
  51f9ca:	lea    rax,[rax+0x100]
  51f9d1:	mov    edx,0x0
  51f9d6:	mov    rsi,rax
  51f9d9:	mov    rax,QWORD PTR [rip+0x196d008]        # 0x1e8c9e8
  51f9e0:	mov    rdi,rax
  51f9e3:	call   0x4b306a
  51f9e8:	mov    DWORD PTR [rbp-0x38],eax
  51f9eb:	jmp    0x51faa5
  51f9f0:	mov    rax,QWORD PTR [rip+0x196d7c9]        # 0x1e8d1c0
  51f9f7:	lea    rax,[rax+0x200]
  51f9fe:	mov    edx,0x0
  51fa03:	mov    rsi,rax
  51fa06:	mov    rax,QWORD PTR [rip+0x196cfdb]        # 0x1e8c9e8
  51fa0d:	mov    rdi,rax
  51fa10:	call   0x4b306a
  51fa15:	mov    DWORD PTR [rbp-0x38],eax
  51fa18:	jmp    0x51faa5
  51fa1d:	mov    rax,QWORD PTR [rip+0x196d79c]        # 0x1e8d1c0
  51fa24:	lea    rax,[rax+0x300]
  51fa2b:	mov    edx,0x0
  51fa30:	mov    rsi,rax
  51fa33:	mov    rax,QWORD PTR [rip+0x196cfae]        # 0x1e8c9e8
  51fa3a:	mov    rdi,rax
  51fa3d:	call   0x4b306a
  51fa42:	mov    DWORD PTR [rbp-0x38],eax
  51fa45:	jmp    0x51faa5
  51fa47:	mov    rax,QWORD PTR [rip+0x196d772]        # 0x1e8d1c0
  51fa4e:	lea    rax,[rax+0x400]
  51fa55:	mov    edx,0x0
  51fa5a:	mov    rsi,rax
  51fa5d:	mov    rax,QWORD PTR [rip+0x196cf84]        # 0x1e8c9e8
  51fa64:	mov    rdi,rax
  51fa67:	call   0x4b306a
  51fa6c:	mov    DWORD PTR [rbp-0x38],eax
  51fa6f:	jmp    0x51faa5
  51fa71:	mov    rax,QWORD PTR [rbp-0x48]
  51fa75:	movzx  eax,BYTE PTR [rax+0x24]
  51fa79:	movsx  eax,al
  51fa7c:	mov    ecx,eax
  51fa7e:	lea    rdx,[rip+0xe4ddbb]        # 0x136d840
  51fa85:	lea    rsi,[rip+0xe4c36c]        # 0x136bdf8
  51fa8c:	mov    edi,0x6
  51fa91:	mov    eax,0x0
  51fa96:	call   0xf6029c
  51fa9b:	mov    eax,0xffffffff
  51faa0:	jmp    0x520d74
  51faa5:	mov    ebx,DWORD PTR [rbp-0x38]
  51faa8:	mov    rax,QWORD PTR [rbp-0x58]
  51faac:	mov    r8d,0x1
  51fab2:	mov    ecx,0x5
  51fab7:	mov    edx,0x0
  51fabc:	mov    esi,ebx
  51fabe:	mov    rdi,rax
  51fac1:	call   0x5ad3f6
  51fac6:	mov    rax,QWORD PTR [rbp-0x48]
  51faca:	movzx  edx,BYTE PTR [rax+0x24]
  51face:	mov    rax,QWORD PTR [rbp-0x58]
  51fad2:	mov    BYTE PTR [rax+0xd0],dl
  51fad8:	mov    rax,QWORD PTR [rbp-0x138]
  51fadf:	mov    rax,QWORD PTR [rax+0x40010]
  51fae6:	mov    rdx,QWORD PTR [rbp-0x138]
  51faed:	mov    rdx,QWORD PTR [rdx+0x40010]
  51faf4:	add    rdx,0x3a8
  51fafb:	mov    rsi,rax
  51fafe:	mov    rdi,rdx
  51fb01:	call   0x76193c
  51fb06:	mov    DWORD PTR [rbp-0x30],0x0
  51fb0d:	mov    DWORD PTR [rbp-0x2c],0x0
  51fb14:	mov    rax,QWORD PTR [rbp-0x48]
  51fb18:	mov    edx,DWORD PTR [rax+0x76]
  51fb1b:	mov    rax,QWORD PTR [rbp-0x48]
  51fb1f:	mov    eax,DWORD PTR [rax+0x72]
  51fb22:	lea    rcx,[rbp-0xf0]
  51fb29:	mov    esi,eax
  51fb2b:	mov    rax,QWORD PTR [rip+0x196e436]        # 0x1e8df68
  51fb32:	mov    rdi,rax
  51fb35:	call   0x6e88d6
  51fb3a:	test   eax,eax
  51fb3c:	sete   al
  51fb3f:	test   al,al
  51fb41:	je     0x51fb60
  51fb43:	mov    DWORD PTR [rbp-0xec],0x0
  51fb4d:	mov    eax,DWORD PTR [rbp-0xec]
  51fb53:	mov    DWORD PTR [rbp-0xf0],eax
  51fb59:	mov    DWORD PTR [rbp-0x2c],0x1
  51fb60:	mov    rax,QWORD PTR [rbp-0x48]
  51fb64:	mov    edx,DWORD PTR [rax+0x76]
  51fb67:	mov    rax,QWORD PTR [rbp-0x48]
  51fb6b:	mov    ecx,DWORD PTR [rax+0x72]
  51fb6e:	mov    rax,QWORD PTR [rbp-0x138]
  51fb75:	mov    rax,QWORD PTR [rax+0x40010]
  51fb7c:	mov    esi,ecx
  51fb7e:	mov    rdi,rax
  51fb81:	call   0x4dcf38
  51fb86:	mov    rax,QWORD PTR [rbp-0x48]
  51fb8a:	mov    ecx,DWORD PTR [rax+0x18a]
  51fb90:	mov    rax,QWORD PTR [rbp-0x138]
  51fb97:	mov    rax,QWORD PTR [rax+0x40010]
  51fb9e:	mov    edx,0x0
  51fba3:	mov    esi,ecx
  51fba5:	mov    rdi,rax
  51fba8:	call   0x4dbf5c
  51fbad:	mov    rax,QWORD PTR [rbp-0x48]
  51fbb1:	movzx  eax,BYTE PTR [rax+0x25]
  51fbb5:	movsx  eax,al
  51fbb8:	mov    DWORD PTR [rbp-0x30],eax
  51fbbb:	mov    rax,QWORD PTR [rbp-0x138]
  51fbc2:	mov    rax,QWORD PTR [rax+0x40010]
  51fbc9:	mov    eax,DWORD PTR [rax+0x278]
  51fbcf:	test   eax,eax
  51fbd1:	jle    0x51fc26
  51fbd3:	mov    rax,QWORD PTR [rbp-0x138]
  51fbda:	mov    rax,QWORD PTR [rax+0x40010]
  51fbe1:	mov    eax,DWORD PTR [rax+0x27c]
  51fbe7:	mov    DWORD PTR [rbp-0x100],eax
  51fbed:	mov    rax,QWORD PTR [rbp-0x138]
  51fbf4:	mov    rax,QWORD PTR [rax+0x40010]
  51fbfb:	mov    eax,DWORD PTR [rax+0x280]
  51fc01:	mov    DWORD PTR [rbp-0xf8],eax
  51fc07:	mov    rax,QWORD PTR [rbp-0x138]
  51fc0e:	mov    rax,QWORD PTR [rax+0x40010]
  51fc15:	mov    eax,DWORD PTR [rax+0x284]
  51fc1b:	mov    DWORD PTR [rbp-0xf4],eax
  51fc21:	jmp    0x51fcbd
  51fc26:	cmp    DWORD PTR [rbp-0x30],0x0
  51fc2a:	je     0x51fc90
  51fc2c:	cmp    DWORD PTR [rbp-0x2c],0x0
  51fc30:	je     0x51fc5c
  51fc32:	mov    DWORD PTR [rbp-0x100],0x65
  51fc3c:	mov    DWORD PTR [rbp-0xfc],0x0
  51fc46:	mov    DWORD PTR [rbp-0xf8],0xc3a0
  51fc50:	mov    DWORD PTR [rbp-0xf4],0x18ae0
  51fc5a:	jmp    0x51fcbd
  51fc5c:	mov    rax,QWORD PTR [rbp-0x48]
  51fc60:	mov    eax,DWORD PTR [rax+0x72]
  51fc63:	mov    DWORD PTR [rbp-0x100],eax
  51fc69:	mov    rax,QWORD PTR [rbp-0x48]
  51fc6d:	mov    eax,DWORD PTR [rax+0x76]
  51fc70:	mov    DWORD PTR [rbp-0xfc],eax
  51fc76:	mov    eax,DWORD PTR [rbp-0xf0]
  51fc7c:	mov    DWORD PTR [rbp-0xf8],eax
  51fc82:	mov    eax,DWORD PTR [rbp-0xec]
  51fc88:	mov    DWORD PTR [rbp-0xf4],eax
  51fc8e:	jmp    0x51fcbd
  51fc90:	mov    rax,QWORD PTR [rbp-0x48]
  51fc94:	mov    eax,DWORD PTR [rax+0x7e]
  51fc97:	mov    DWORD PTR [rbp-0x100],eax
  51fc9d:	mov    rax,QWORD PTR [rbp-0x48]
  51fca1:	mov    eax,DWORD PTR [rax+0x82]
  51fca7:	mov    DWORD PTR [rbp-0xf8],eax
  51fcad:	mov    rax,QWORD PTR [rbp-0x48]
  51fcb1:	mov    eax,DWORD PTR [rax+0x86]
  51fcb7:	mov    DWORD PTR [rbp-0xf4],eax
  51fcbd:	mov    eax,DWORD PTR [rbp-0x100]
  51fcc3:	mov    esi,eax
  51fcc5:	mov    rax,QWORD PTR [rip+0x196e29c]        # 0x1e8df68
  51fccc:	mov    rdi,rax
  51fccf:	call   0x6e6fb8
  51fcd4:	mov    DWORD PTR [rbp-0x34],eax
  51fcd7:	cmp    DWORD PTR [rbp-0x34],0x0
  51fcdb:	jns    0x51fd12
  51fcdd:	mov    eax,DWORD PTR [rbp-0x100]
  51fce3:	mov    edx,DWORD PTR [rbp-0x34]
  51fce6:	mov    r8d,edx
  51fce9:	mov    ecx,eax
  51fceb:	lea    rdx,[rip+0xe4db4e]        # 0x136d840
  51fcf2:	lea    rsi,[rip+0xe4c12f]        # 0x136be28
  51fcf9:	mov    edi,0x6
  51fcfe:	mov    eax,0x0
  51fd03:	call   0xf6029c
  51fd08:	mov    eax,0xffffffff
  51fd0d:	jmp    0x520d74
  51fd12:	mov    rax,QWORD PTR [rbp-0x58]
  51fd16:	lea    r8,[rax+0x90]
  51fd1d:	mov    rax,QWORD PTR [rbp-0x58]
  51fd21:	lea    rdi,[rax+0x8c]
  51fd28:	mov    rax,QWORD PTR [rbp-0x58]
  51fd2c:	lea    r9,[rax+0x84]
  51fd33:	mov    rax,QWORD PTR [rbp-0x58]
  51fd37:	lea    r10,[rax+0x80]
  51fd3e:	mov    rax,QWORD PTR [rbp-0x58]
  51fd42:	lea    rsi,[rax+0x7c]
  51fd46:	mov    edx,DWORD PTR [rbp-0xf4]
  51fd4c:	mov    eax,DWORD PTR [rbp-0xf8]
  51fd52:	mov    rcx,QWORD PTR [rip+0x196e20f]        # 0x1e8df68
  51fd59:	mov    rbx,QWORD PTR [rcx]
  51fd5c:	mov    ecx,DWORD PTR [rbp-0x34]
  51fd5f:	movsxd rcx,ecx
  51fd62:	imul   rcx,rcx,0xc70
  51fd69:	add    rbx,rcx
  51fd6c:	mov    QWORD PTR [rsp+0x8],r8
  51fd71:	mov    QWORD PTR [rsp],rdi
  51fd75:	mov    r8,r10
  51fd78:	mov    rcx,rsi
  51fd7b:	mov    esi,eax
  51fd7d:	mov    rdi,rbx
  51fd80:	call   0x6d9ade
  51fd85:	mov    rax,QWORD PTR [rbp-0x58]
  51fd89:	mov    eax,DWORD PTR [rax+0x7c]
  51fd8c:	test   eax,eax
  51fd8e:	jns    0x51fece
  51fd94:	mov    DWORD PTR [rbp-0x100],0x65
  51fd9e:	mov    DWORD PTR [rbp-0xfc],0x0
  51fda8:	mov    DWORD PTR [rbp-0xf8],0xc3a0
  51fdb2:	mov    DWORD PTR [rbp-0xf4],0x18ae0
  51fdbc:	mov    eax,DWORD PTR [rbp-0x100]
  51fdc2:	mov    esi,eax
  51fdc4:	mov    rax,QWORD PTR [rip+0x196e19d]        # 0x1e8df68
  51fdcb:	mov    rdi,rax
  51fdce:	call   0x6e6fb8
  51fdd3:	mov    DWORD PTR [rbp-0x34],eax
  51fdd6:	cmp    DWORD PTR [rbp-0x34],0x0
  51fdda:	jns    0x51fe11
  51fddc:	mov    eax,DWORD PTR [rbp-0x100]
  51fde2:	mov    edx,DWORD PTR [rbp-0x34]
  51fde5:	mov    r8d,edx
  51fde8:	mov    ecx,eax
  51fdea:	lea    rdx,[rip+0xe4da4f]        # 0x136d840
  51fdf1:	lea    rsi,[rip+0xe4c070]        # 0x136be68
  51fdf8:	mov    edi,0x6
  51fdfd:	mov    eax,0x0
  51fe02:	call   0xf6029c
  51fe07:	mov    eax,0xffffffff
  51fe0c:	jmp    0x520d74
  51fe11:	mov    rax,QWORD PTR [rbp-0x58]
  51fe15:	lea    r8,[rax+0x90]
  51fe1c:	mov    rax,QWORD PTR [rbp-0x58]
  51fe20:	lea    rdi,[rax+0x8c]
  51fe27:	mov    rax,QWORD PTR [rbp-0x58]
  51fe2b:	lea    r9,[rax+0x84]
  51fe32:	mov    rax,QWORD PTR [rbp-0x58]
  51fe36:	lea    r10,[rax+0x80]
  51fe3d:	mov    rax,QWORD PTR [rbp-0x58]
  51fe41:	lea    rsi,[rax+0x7c]
  51fe45:	mov    edx,DWORD PTR [rbp-0xf4]
  51fe4b:	mov    eax,DWORD PTR [rbp-0xf8]
  51fe51:	mov    rcx,QWORD PTR [rip+0x196e110]        # 0x1e8df68
  51fe58:	mov    rbx,QWORD PTR [rcx]
  51fe5b:	mov    ecx,DWORD PTR [rbp-0x34]
  51fe5e:	movsxd rcx,ecx
  51fe61:	imul   rcx,rcx,0xc70
  51fe68:	add    rbx,rcx
  51fe6b:	mov    QWORD PTR [rsp+0x8],r8
  51fe70:	mov    QWORD PTR [rsp],rdi
  51fe74:	mov    r8,r10
  51fe77:	mov    rcx,rsi
  51fe7a:	mov    esi,eax
  51fe7c:	mov    rdi,rbx
  51fe7f:	call   0x6d9ade
  51fe84:	mov    rax,QWORD PTR [rbp-0x58]
  51fe88:	mov    eax,DWORD PTR [rax+0x7c]
  51fe8b:	test   eax,eax
  51fe8d:	jns    0x51fece
  51fe8f:	mov    rax,QWORD PTR [rbp-0x58]
  51fe93:	mov    ecx,DWORD PTR [rax+0x7c]
  51fe96:	mov    eax,DWORD PTR [rbp-0x100]
  51fe9c:	mov    edx,DWORD PTR [rbp-0x34]
  51fe9f:	mov    r9d,ecx
  51fea2:	mov    r8d,edx
  51fea5:	mov    ecx,eax
  51fea7:	lea    rdx,[rip+0xe4d992]        # 0x136d840
  51feae:	lea    rsi,[rip+0xe4bff3]        # 0x136bea8
  51feb5:	mov    edi,0x6
  51feba:	mov    eax,0x0
  51febf:	call   0xf6029c
  51fec4:	mov    eax,0xffffffff
  51fec9:	jmp    0x520d74
  51fece:	mov    edx,DWORD PTR [rbp-0x100]
  51fed4:	mov    rax,QWORD PTR [rbp-0x58]
  51fed8:	mov    DWORD PTR [rax+0x70],edx
  51fedb:	mov    rax,QWORD PTR [rbp-0x58]
  51fedf:	mov    edx,DWORD PTR [rbp-0x34]
  51fee2:	mov    DWORD PTR [rax+0x74],edx
  51fee5:	mov    rax,QWORD PTR [rbp-0x58]
  51fee9:	mov    DWORD PTR [rax+0x88],0x0
  51fef3:	mov    rax,QWORD PTR [rbp-0x58]
  51fef7:	mov    DWORD PTR [rax+0x15c],0x5
  51ff01:	mov    rax,QWORD PTR [rbp-0x48]
  51ff05:	mov    eax,DWORD PTR [rax+0xba]
  51ff0b:	movzx  edx,ax
  51ff0e:	mov    rax,QWORD PTR [rbp-0x58]
  51ff12:	mov    DWORD PTR [rax+0x1814],edx
  51ff18:	mov    rax,QWORD PTR [rbp-0x48]
  51ff1c:	mov    eax,DWORD PTR [rax+0xbe]
  51ff22:	mov    edx,eax
  51ff24:	mov    rax,QWORD PTR [rbp-0x58]
  51ff28:	mov    WORD PTR [rax+0x1818],dx
  51ff2f:	mov    rax,QWORD PTR [rbp-0x48]
  51ff33:	mov    eax,DWORD PTR [rax+0xc2]
  51ff39:	mov    edx,eax
  51ff3b:	mov    rax,QWORD PTR [rbp-0x58]
  51ff3f:	mov    WORD PTR [rax+0x1820],dx
  51ff46:	mov    rax,QWORD PTR [rbp-0x48]
  51ff4a:	mov    eax,DWORD PTR [rax+0xc6]
  51ff50:	movzx  edx,ax
  51ff53:	mov    rax,QWORD PTR [rbp-0x58]
  51ff57:	mov    DWORD PTR [rax+0x181c],edx
  51ff5d:	mov    rax,QWORD PTR [rbp-0x48]
  51ff61:	mov    eax,DWORD PTR [rax+0xca]
  51ff67:	mov    edx,eax
  51ff69:	mov    rax,QWORD PTR [rbp-0x58]
  51ff6d:	mov    WORD PTR [rax+0x1822],dx
  51ff74:	mov    rax,QWORD PTR [rbp-0x48]
  51ff78:	mov    eax,DWORD PTR [rax+0xba]
  51ff7e:	shr    eax,0x10
  51ff81:	mov    edx,eax
  51ff83:	mov    rax,QWORD PTR [rbp-0x58]
  51ff87:	mov    DWORD PTR [rax+0x182c],edx
  51ff8d:	mov    rax,QWORD PTR [rbp-0x48]
  51ff91:	mov    eax,DWORD PTR [rax+0xbe]
  51ff97:	shr    eax,0x10
  51ff9a:	mov    edx,eax
  51ff9c:	mov    rax,QWORD PTR [rbp-0x58]
  51ffa0:	mov    DWORD PTR [rax+0x1830],edx
  51ffa6:	mov    rax,QWORD PTR [rbp-0x48]
  51ffaa:	mov    eax,DWORD PTR [rax+0xc2]
  51ffb0:	shr    eax,0x10
  51ffb3:	mov    edx,eax
  51ffb5:	mov    rax,QWORD PTR [rbp-0x58]
  51ffb9:	mov    DWORD PTR [rax+0x1838],edx
  51ffbf:	mov    rax,QWORD PTR [rbp-0x48]
  51ffc3:	mov    eax,DWORD PTR [rax+0xc6]
  51ffc9:	shr    eax,0x10
  51ffcc:	mov    edx,eax
  51ffce:	mov    rax,QWORD PTR [rbp-0x58]
  51ffd2:	mov    DWORD PTR [rax+0x1834],edx
  51ffd8:	mov    rax,QWORD PTR [rbp-0x48]
  51ffdc:	mov    eax,DWORD PTR [rax+0xca]
  51ffe2:	shr    eax,0x10
  51ffe5:	mov    edx,eax
  51ffe7:	mov    rax,QWORD PTR [rbp-0x58]
  51ffeb:	mov    DWORD PTR [rax+0x183c],edx
  51fff1:	mov    rax,QWORD PTR [rbp-0x48]
  51fff5:	movzx  eax,BYTE PTR [rax+0x69]
  51fff9:	mov    edx,eax
  51fffb:	mov    rax,QWORD PTR [rbp-0x58]
  51ffff:	mov    BYTE PTR [rax+0xd2],dl
  520005:	mov    rax,QWORD PTR [rbp-0x58]
  520009:	movzx  eax,BYTE PTR [rax+0xd2]
  520010:	movsx  eax,al
  520013:	mov    esi,eax
  520015:	mov    rax,QWORD PTR [rip+0x196e4ac]        # 0x1e8e4c8
  52001c:	lea    rdi,[rax+0x28]
  520020:	call   0x4cd2b8
  520025:	mov    edx,eax
  520027:	mov    rax,QWORD PTR [rbp-0x58]
  52002b:	mov    BYTE PTR [rax+0xd3],dl
  520031:	mov    rax,QWORD PTR [rbp-0x58]
  520035:	movzx  eax,BYTE PTR [rax+0xd2]
  52003c:	movsx  eax,al
  52003f:	mov    esi,eax
  520041:	mov    rax,QWORD PTR [rip+0x196e480]        # 0x1e8e4c8
  520048:	lea    rdi,[rax+0x28]
  52004c:	call   0x4cd8f8
  520051:	mov    edx,eax
  520053:	mov    rax,QWORD PTR [rbp-0x58]
  520057:	mov    BYTE PTR [rax+0xd4],dl
  52005d:	mov    rax,QWORD PTR [rbp-0x48]
  520061:	mov    eax,DWORD PTR [rax+0xea]
  520067:	mov    rdx,QWORD PTR [rbp-0x58]
  52006b:	lea    rbx,[rdx+0x1c0]
  520072:	mov    ecx,0x0
  520077:	mov    edx,eax
  520079:	mov    esi,0x4
  52007e:	mov    rdi,rbx
  520081:	call   0x60abe0
  520086:	mov    rax,QWORD PTR [rbp-0x48]
  52008a:	mov    eax,DWORD PTR [rax+0xee]
  520090:	mov    rdx,QWORD PTR [rbp-0x58]
  520094:	lea    rbx,[rdx+0x1c0]
  52009b:	mov    ecx,0x0
  5200a0:	mov    edx,eax
  5200a2:	mov    esi,0x3
  5200a7:	mov    rdi,rbx
  5200aa:	call   0x60abe0
  5200af:	mov    eax,DWORD PTR [rbp-0x40]
  5200b2:	mov    edx,eax
  5200b4:	mov    rax,QWORD PTR [rbp-0x58]
  5200b8:	mov    WORD PTR [rax+0xd6],dx
  5200bf:	mov    rax,QWORD PTR [rbp-0x138]
  5200c6:	mov    rax,QWORD PTR [rax+0x40010]
  5200cd:	lea    rdx,[rax+0x268]
  5200d4:	mov    eax,DWORD PTR [rbp-0x3c]
  5200d7:	mov    esi,eax
  5200d9:	mov    rdi,rdx
  5200dc:	call   0xadd2d8
  5200e1:	mov    rax,QWORD PTR [rbp-0x48]
  5200e5:	mov    eax,DWORD PTR [rax+0xb6]
  5200eb:	movsxd rdx,eax
  5200ee:	mov    rax,QWORD PTR [rbp-0x58]
  5200f2:	mov    QWORD PTR [rax+0x1800],rdx
  5200f9:	mov    rax,QWORD PTR [rbp-0x50]
  5200fd:	movzx  eax,WORD PTR [rax+0x8]
  520101:	cmp    ax,0x5
  520105:	jbe    0x520118
  520107:	mov    rax,QWORD PTR [rbp-0x48]
  52010b:	movzx  eax,WORD PTR [rax+0x1a8]
  520112:	movsx  rax,ax
  520116:	jmp    0x52011d
  520118:	mov    eax,0x0
  52011d:	mov    QWORD PTR [rbp-0x28],rax
  520121:	mov    rax,QWORD PTR [rbp-0x58]
  520125:	mov    rdx,QWORD PTR [rax+0x1800]
  52012c:	mov    rax,QWORD PTR [rbp-0x28]
  520130:	imul   rax,rax,0x77359400
  520137:	add    rdx,rax
  52013a:	mov    rax,QWORD PTR [rbp-0x58]
  52013e:	mov    QWORD PTR [rax+0x1800],rdx
  520145:	mov    rax,QWORD PTR [rbp-0x138]
  52014c:	mov    rax,QWORD PTR [rax+0x40010]
  520153:	mov    rdx,QWORD PTR [rbp-0x48]
  520157:	mov    edx,DWORD PTR [rdx+0xce]
  52015d:	mov    DWORD PTR [rax+0x87180],edx
  520163:	mov    rax,QWORD PTR [rbp-0x48]
  520167:	movzx  eax,BYTE PTR [rax+0x24]
  52016b:	cmp    al,0x1
  52016d:	jle    0x520176
  52016f:	mov    eax,0x2
  520174:	jmp    0x52017b
  520176:	mov    eax,0x1
  52017b:	mov    rdx,QWORD PTR [rbp-0x58]
  52017f:	mov    BYTE PTR [rdx+0xd1],al
  520185:	mov    rax,QWORD PTR [rbp-0x58]
  520189:	mov    rdi,rax
  52018c:	call   0x5c3a7e
  520191:	mov    rax,QWORD PTR [rbp-0x48]
  520195:	mov    eax,DWORD PTR [rax+0xde]
  52019b:	mov    rdx,QWORD PTR [rbp-0x58]
  52019f:	lea    rbx,[rdx+0x1c0]
  5201a6:	mov    ecx,0x0
  5201ab:	mov    edx,eax
  5201ad:	mov    esi,0x2
  5201b2:	mov    rdi,rbx
  5201b5:	call   0x60abe0
  5201ba:	mov    rax,QWORD PTR [rbp-0x48]
  5201be:	mov    eax,DWORD PTR [rax+0xe6]
  5201c4:	mov    rdx,QWORD PTR [rbp-0x58]
  5201c8:	lea    rbx,[rdx+0x1c0]
  5201cf:	mov    ecx,0x0
  5201d4:	mov    edx,eax
  5201d6:	mov    esi,0xf
  5201db:	mov    rdi,rbx
  5201de:	call   0x60abe0
  5201e3:	mov    rax,QWORD PTR [rbp-0x48]
  5201e7:	mov    eax,DWORD PTR [rax+0xe2]
  5201ed:	mov    rdx,QWORD PTR [rbp-0x58]
  5201f1:	lea    rbx,[rdx+0x1c0]
  5201f8:	mov    ecx,0x0
  5201fd:	mov    edx,eax
  5201ff:	mov    esi,0x11
  520204:	mov    rdi,rbx
  520207:	call   0x60abe0
  52020c:	mov    rax,QWORD PTR [rbp-0x48]
  520210:	lea    rdx,[rax+0x4]
  520214:	mov    rax,QWORD PTR [rbp-0x58]
  520218:	add    rax,0xac
  52021e:	mov    rsi,rdx
  520221:	mov    rdi,rax
  520224:	call   0x44b3e8
  520229:	mov    rax,QWORD PTR [rbp-0x58]
  52022d:	add    rax,0xac
  520233:	mov    edx,0x0
  520238:	mov    rsi,rax
  52023b:	mov    rax,QWORD PTR [rip+0x196c7a6]        # 0x1e8c9e8
  520242:	mov    rdi,rax
  520245:	call   0x4b306a
  52024a:	mov    rdx,QWORD PTR [rbp-0x58]
  52024e:	mov    DWORD PTR [rdx+0xcc],eax
  520254:	mov    rax,QWORD PTR [rbp-0x48]
  520258:	lea    rdx,[rax+0x46]
  52025c:	mov    rax,QWORD PTR [rbp-0x138]
  520263:	mov    rax,QWORD PTR [rax+0x40010]
  52026a:	add    rax,0x380
  520270:	mov    rsi,rdx
  520273:	mov    rdi,rax
  520276:	call   0x44b3e8
  52027b:	mov    rax,QWORD PTR [rbp-0x138]
  520282:	lea    rdx,[rax+0x40010]
  520289:	mov    rax,QWORD PTR [rbp-0x48]
  52028d:	add    rax,0x46
  520291:	mov    QWORD PTR [rbp-0xb8],rax
  520298:	lea    rcx,[rbp-0xb8]
  52029f:	lea    rax,[rbp-0xd0]
  5202a6:	mov    rsi,rcx
  5202a9:	mov    rdi,rax
  5202ac:	call   0x52cdfc
  5202b1:	lea    rdx,[rbp-0xd0]
  5202b8:	lea    rax,[rbp-0xe0]
  5202bf:	mov    rsi,rdx
  5202c2:	mov    rdi,rax
  5202c5:	call   0x52ce2c
  5202ca:	lea    rax,[rbp-0xe0]
  5202d1:	mov    rsi,rax
  5202d4:	mov    rax,QWORD PTR [rip+0x196e1ed]        # 0x1e8e4c8
  5202db:	lea    rdi,[rax+0x172c50]
  5202e2:	call   0x52ce58
  5202e7:	mov    rcx,rax
  5202ea:	mov    eax,edx
  5202ec:	mov    QWORD PTR [rbp-0x160],rcx
  5202f3:	mov    DWORD PTR [rbp-0x158],eax
  5202f9:	mov    rax,QWORD PTR [rbp-0x160]
  520300:	mov    QWORD PTR [rbp-0x110],rax
  520307:	movzx  eax,BYTE PTR [rbp-0x158]
  52030e:	mov    BYTE PTR [rbp-0x108],al
  520314:	mov    rax,QWORD PTR [rbp-0x138]
  52031b:	lea    rdx,[rax+0x40010]
  520322:	mov    rax,QWORD PTR [rbp-0x48]
  520326:	add    rax,0x4
  52032a:	mov    QWORD PTR [rbp-0x88],rax
  520331:	lea    rcx,[rbp-0x88]
  520338:	lea    rax,[rbp-0xa0]
  52033f:	mov    rsi,rcx
  520342:	mov    rdi,rax
  520345:	call   0x52cdfc
  52034a:	lea    rdx,[rbp-0xa0]
  520351:	lea    rax,[rbp-0xb0]
  520358:	mov    rsi,rdx
  52035b:	mov    rdi,rax
  52035e:	call   0x52ce2c
  520363:	lea    rax,[rbp-0xb0]
  52036a:	mov    rsi,rax
  52036d:	mov    rax,QWORD PTR [rip+0x196e154]        # 0x1e8e4c8
  520374:	lea    rdi,[rax+0x172c80]
  52037b:	call   0x52ce58
  520380:	mov    rcx,rax
  520383:	mov    eax,edx
  520385:	mov    QWORD PTR [rbp-0x160],rcx
  52038c:	mov    DWORD PTR [rbp-0x158],eax
  520392:	mov    rax,QWORD PTR [rbp-0x160]
  520399:	mov    QWORD PTR [rbp-0x120],rax
  5203a0:	movzx  eax,BYTE PTR [rbp-0x158]
  5203a7:	mov    BYTE PTR [rbp-0x118],al
  5203ad:	mov    rax,QWORD PTR [rbp-0x138]
  5203b4:	lea    rdx,[rax+0x40010]
  5203bb:	mov    rcx,QWORD PTR [rbp-0x48]
  5203bf:	lea    rax,[rbp-0x70]
  5203c3:	mov    rsi,rcx
  5203c6:	mov    rdi,rax
  5203c9:	call   0x52cea0
  5203ce:	lea    rdx,[rbp-0x70]
  5203d2:	lea    rax,[rbp-0x80]
  5203d6:	mov    rsi,rdx
  5203d9:	mov    rdi,rax
  5203dc:	call   0x52cece
  5203e1:	lea    rax,[rbp-0x80]
  5203e5:	mov    rsi,rax
  5203e8:	mov    rax,QWORD PTR [rip+0x196e0d9]        # 0x1e8e4c8
  5203ef:	lea    rdi,[rax+0x172cb0]
  5203f6:	call   0x52cef8
  5203fb:	mov    rcx,rax
  5203fe:	mov    eax,edx
  520400:	mov    QWORD PTR [rbp-0x160],rcx
  520407:	mov    DWORD PTR [rbp-0x158],eax
  52040d:	mov    rax,QWORD PTR [rbp-0x160]
  520414:	mov    QWORD PTR [rbp-0x130],rax
  52041b:	movzx  eax,BYTE PTR [rbp-0x158]
  520422:	mov    BYTE PTR [rbp-0x128],al
  520428:	mov    rax,QWORD PTR [rbp-0x138]
  52042f:	mov    rax,QWORD PTR [rax+0x40010]
  520436:	mov    rdx,QWORD PTR [rbp-0x48]
  52043a:	mov    edx,DWORD PTR [rdx]
  52043c:	mov    DWORD PTR [rax+0x198],edx
  520442:	mov    rax,QWORD PTR [rbp-0x138]
  520449:	mov    rax,QWORD PTR [rax+0x40010]
  520450:	mov    rdx,QWORD PTR [rip+0x196e071]        # 0x1e8e4c8
  520457:	mov    edx,DWORD PTR [rdx+0x24]
  52045a:	mov    DWORD PTR [rax+0x300],edx
  520460:	mov    rax,QWORD PTR [rbp-0x138]
  520467:	mov    rax,QWORD PTR [rax+0x40010]
  52046e:	mov    rdx,QWORD PTR [rbp-0x48]
  520472:	mov    edx,DWORD PTR [rdx+0xf6]
  520478:	mov    DWORD PTR [rax+0x87178],edx
  52047e:	mov    rax,QWORD PTR [rbp-0x138]
  520485:	mov    rax,QWORD PTR [rax+0x40010]
  52048c:	mov    rdx,QWORD PTR [rbp-0x48]
  520490:	mov    edx,DWORD PTR [rdx+0x116]
  520496:	mov    edx,edx
  520498:	mov    QWORD PTR [rax+0x6858],rdx
  52049f:	mov    rax,QWORD PTR [rbp-0x138]
  5204a6:	mov    rax,QWORD PTR [rax+0x40010]
  5204ad:	mov    rdx,QWORD PTR [rbp-0x48]
  5204b1:	mov    edx,DWORD PTR [rdx+0x11e]
  5204b7:	mov    DWORD PTR [rax+0x6868],edx
  5204bd:	mov    rax,QWORD PTR [rbp-0x138]
  5204c4:	mov    rax,QWORD PTR [rax+0x40010]
  5204cb:	mov    rdx,QWORD PTR [rbp-0x48]
  5204cf:	mov    edx,DWORD PTR [rdx+0x166]
  5204d5:	mov    DWORD PTR [rax+0x6020],edx
  5204db:	mov    rax,QWORD PTR [rbp-0x138]
  5204e2:	mov    rax,QWORD PTR [rax+0x40010]
  5204e9:	mov    rdx,QWORD PTR [rbp-0x48]
  5204ed:	mov    edx,DWORD PTR [rdx+0x16a]
  5204f3:	mov    DWORD PTR [rax+0x6024],edx
  5204f9:	mov    rax,QWORD PTR [rbp-0x138]
  520500:	mov    rax,QWORD PTR [rax+0x40010]
  520507:	mov    rdx,QWORD PTR [rbp-0x48]
  52050b:	mov    edx,DWORD PTR [rdx+0x16e]
  520511:	mov    DWORD PTR [rax+0x92a90],edx
  520517:	mov    rax,QWORD PTR [rbp-0x138]
  52051e:	mov    rax,QWORD PTR [rax+0x40010]
  520525:	mov    DWORD PTR [rax+0x6870],0x0
  52052f:	mov    rax,QWORD PTR [rbp-0x48]
  520533:	mov    eax,DWORD PTR [rax+0xf2]
  520539:	mov    rdx,QWORD PTR [rbp-0x138]
  520540:	mov    rdx,QWORD PTR [rdx+0x40010]
  520547:	lea    rcx,[rdx+0x5fd0]
  52054e:	mov    edx,0x1
  520553:	mov    esi,eax
  520555:	mov    rdi,rcx
  520558:	call   0x5188e2
  52055d:	mov    rax,QWORD PTR [rbp-0x138]
  520564:	mov    rax,QWORD PTR [rax+0x40010]
  52056b:	mov    rdx,QWORD PTR [rbp-0x48]
  52056f:	mov    edx,DWORD PTR [rdx+0x102]
  520575:	mov    DWORD PTR [rax+0x87198],edx
  52057b:	mov    rax,QWORD PTR [rbp-0x138]
  520582:	mov    rax,QWORD PTR [rax+0x40010]
  520589:	mov    rdx,QWORD PTR [rbp-0x48]
  52058d:	mov    edx,DWORD PTR [rdx+0x182]
  520593:	mov    DWORD PTR [rax+0x87188],edx
  520599:	mov    rax,QWORD PTR [rbp-0x138]
  5205a0:	mov    rax,QWORD PTR [rax+0x40010]
  5205a7:	mov    rdx,QWORD PTR [rbp-0x48]
  5205ab:	mov    edx,DWORD PTR [rdx+0x186]
  5205b1:	mov    DWORD PTR [rax+0x8718c],edx
  5205b7:	mov    rax,QWORD PTR [rbp-0x48]
  5205bb:	movzx  eax,WORD PTR [rax+0x196]
  5205c2:	movzx  ebx,ax
  5205c5:	mov    rax,QWORD PTR [rbp-0x138]
  5205cc:	mov    rax,QWORD PTR [rax+0x40010]
  5205d3:	mov    esi,0x0
  5205d8:	mov    rdi,rax
  5205db:	call   0x4e2bba
  5205e0:	mov    edx,ebx
  5205e2:	sub    edx,eax
  5205e4:	mov    rax,QWORD PTR [rbp-0x138]
  5205eb:	mov    rax,QWORD PTR [rax+0x40010]
  5205f2:	mov    r8d,edx
  5205f5:	mov    rcx,rax
  5205f8:	mov    edx,0x0
  5205fd:	mov    esi,0x0
  520602:	mov    rax,QWORD PTR [rip+0x196debf]        # 0x1e8e4c8
  520609:	lea    rdi,[rax+0x28]
  52060d:	call   0x4cb5ea
  520612:	mov    rax,QWORD PTR [rbp-0x48]
  520616:	movzx  eax,WORD PTR [rax+0x198]
  52061d:	movzx  ebx,ax
  520620:	mov    rax,QWORD PTR [rbp-0x138]
  520627:	mov    rax,QWORD PTR [rax+0x40010]
  52062e:	mov    esi,0x1
  520633:	mov    rdi,rax
  520636:	call   0x4e2bba
  52063b:	mov    edx,ebx
  52063d:	sub    edx,eax
  52063f:	mov    rax,QWORD PTR [rbp-0x138]
  520646:	mov    rax,QWORD PTR [rax+0x40010]
  52064d:	mov    r8d,edx
  520650:	mov    rcx,rax
  520653:	mov    edx,0x0
  520658:	mov    esi,0x1
  52065d:	mov    rax,QWORD PTR [rip+0x196de64]        # 0x1e8e4c8
  520664:	lea    rdi,[rax+0x28]
  520668:	call   0x4cb5ea
  52066d:	mov    rax,QWORD PTR [rbp-0x48]
  520671:	movzx  eax,WORD PTR [rax+0x19c]
  520678:	movzx  esi,ax
  52067b:	mov    rax,QWORD PTR [rbp-0x48]
  52067f:	movzx  eax,WORD PTR [rax+0x19a]
  520686:	movzx  ecx,ax
  520689:	mov    rax,QWORD PTR [rbp-0x48]
  52068d:	movzx  eax,WORD PTR [rax+0x1a0]
  520694:	movzx  edx,ax
  520697:	mov    rax,QWORD PTR [rbp-0x48]
  52069b:	movzx  eax,WORD PTR [rax+0x19e]
  5206a2:	movzx  ebx,ax
  5206a5:	mov    rax,QWORD PTR [rbp-0x138]
  5206ac:	mov    rax,QWORD PTR [rax+0x40010]
  5206b3:	mov    r8d,esi
  5206b6:	mov    esi,ebx
  5206b8:	mov    rdi,rax
  5206bb:	call   0x4e336e
  5206c0:	mov    rax,QWORD PTR [rbp-0x138]
  5206c7:	mov    rax,QWORD PTR [rax+0x40010]
  5206ce:	add    rax,0xc0
  5206d4:	mov    rdi,rax
  5206d7:	call   0x4f2a5e
  5206dc:	mov    BYTE PTR [rbp-0x19],0x0
  5206e0:	mov    WORD PTR [rbp-0x18],0x0
  5206e6:	mov    BYTE PTR [rbp-0x15],0x0
  5206ea:	mov    DWORD PTR [rbp-0x14],0x0
  5206f1:	jmp    0x520781
  5206f6:	mov    edx,DWORD PTR [rbp-0x14]
  5206f9:	mov    rax,QWORD PTR [rbp-0x48]
  5206fd:	movsxd rdx,edx
  520700:	add    rdx,0x48
  520704:	mov    eax,DWORD PTR [rax+rdx*4+0x2]
  520708:	test   eax,eax
  52070a:	je     0x52077d
  52070c:	mov    edx,DWORD PTR [rbp-0x14]
  52070f:	mov    rax,QWORD PTR [rbp-0x48]
  520713:	movsxd rdx,edx
  520716:	add    rdx,0x48
  52071a:	mov    eax,DWORD PTR [rax+rdx*4+0x2]
  52071e:	shr    eax,0x18
  520721:	mov    BYTE PTR [rbp-0x15],al
  520724:	mov    edx,DWORD PTR [rbp-0x14]
  520727:	mov    rax,QWORD PTR [rbp-0x48]
  52072b:	movsxd rdx,edx
  52072e:	add    rdx,0x48
  520732:	mov    eax,DWORD PTR [rax+rdx*4+0x2]
  520736:	shr    eax,0x10
  520739:	mov    BYTE PTR [rbp-0x19],al
  52073c:	mov    edx,DWORD PTR [rbp-0x14]
  52073f:	mov    rax,QWORD PTR [rbp-0x48]
  520743:	movsxd rdx,edx
  520746:	add    rdx,0x48
  52074a:	mov    eax,DWORD PTR [rax+rdx*4+0x2]
  52074e:	mov    WORD PTR [rbp-0x18],ax
  520752:	movzx  ecx,BYTE PTR [rbp-0x15]
  520756:	movzx  edx,WORD PTR [rbp-0x18]
  52075a:	movzx  eax,BYTE PTR [rbp-0x19]
  52075e:	mov    rbx,QWORD PTR [rbp-0x138]
  520765:	mov    rbx,QWORD PTR [rbx+0x40010]
  52076c:	add    rbx,0xc0
  520773:	mov    esi,eax
  520775:	mov    rdi,rbx
  520778:	call   0x6303ce
  52077d:	add    DWORD PTR [rbp-0x14],0x1
  520781:	cmp    DWORD PTR [rbp-0x14],0x7
  520785:	setle  al
  520788:	test   al,al
  52078a:	jne    0x5206f6
  520790:	mov    rax,QWORD PTR [rbp-0x138]
  520797:	mov    rax,QWORD PTR [rax+0x40010]
  52079e:	mov    rdx,QWORD PTR [rbp-0x48]
  5207a2:	mov    edx,DWORD PTR [rdx+0x142]
  5207a8:	mov    DWORD PTR [rax+0xc0],edx
  5207ae:	mov    rax,QWORD PTR [rbp-0x48]
  5207b2:	lea    rcx,[rax+0x146]
  5207b9:	mov    rax,QWORD PTR [rbp-0x138]
  5207c0:	mov    rax,QWORD PTR [rax+0x40010]
  5207c7:	add    rax,0x109
  5207cd:	mov    edx,0x20
  5207d2:	mov    rsi,rcx
  5207d5:	mov    rdi,rax
  5207d8:	call   0x44bfc8
  5207dd:	mov    rax,QWORD PTR [rbp-0x138]
  5207e4:	mov    rax,QWORD PTR [rax+0x40010]
  5207eb:	mov    rdx,QWORD PTR [rbp-0x48]
  5207ef:	mov    edx,DWORD PTR [rdx+0x10e]
  5207f5:	mov    edx,edx
  5207f7:	mov    QWORD PTR [rax+0x6860],rdx
  5207fe:	mov    rax,QWORD PTR [rbp-0x138]
  520805:	mov    rax,QWORD PTR [rax+0x40010]
  52080c:	mov    rdx,QWORD PTR [rbp-0x48]
  520810:	mov    edx,DWORD PTR [rdx+0x112]
  520816:	mov    DWORD PTR [rax+0x6824],edx
  52081c:	mov    rax,QWORD PTR [rbp-0x138]
  520823:	mov    rax,QWORD PTR [rax+0x40010]
  52082a:	mov    rdx,QWORD PTR [rbp-0x48]
  52082e:	mov    edx,DWORD PTR [rdx+0xfe]
  520834:	mov    DWORD PTR [rax+0x6820],edx
  52083a:	mov    rax,QWORD PTR [rbp-0x138]
  520841:	mov    rax,QWORD PTR [rax+0x40010]
  520848:	mov    rdx,QWORD PTR [rbp-0x48]
  52084c:	mov    edx,DWORD PTR [rdx+0x11a]
  520852:	mov    DWORD PTR [rax+0x87184],edx
  520858:	mov    rax,QWORD PTR [rbp-0x58]
  52085c:	movzx  eax,WORD PTR [rax+0xd6]
  520863:	cwde
  520864:	mov    rdx,QWORD PTR [rbp-0x138]
  52086b:	mov    rdx,QWORD PTR [rdx+0x40010]
  520872:	add    rdx,0x3a8
  520879:	mov    esi,eax
  52087b:	mov    rdi,rdx
  52087e:	call   0x4f2662
  520883:	mov    rax,QWORD PTR [rbp-0x48]
  520887:	mov    eax,DWORD PTR [rax+0xae]
  52088d:	mov    rdx,QWORD PTR [rbp-0x138]
  520894:	mov    rdx,QWORD PTR [rdx+0x40010]
  52089b:	lea    rcx,[rdx+0x3a8]
  5208a2:	mov    edx,eax
  5208a4:	mov    esi,0x2
  5208a9:	mov    rdi,rcx
  5208ac:	call   0x7683da
  5208b1:	mov    rax,QWORD PTR [rbp-0x48]
  5208b5:	mov    eax,DWORD PTR [rax+0xaa]
  5208bb:	mov    rdx,QWORD PTR [rbp-0x138]
  5208c2:	mov    rdx,QWORD PTR [rdx+0x40010]
  5208c9:	lea    rcx,[rdx+0x3a8]
  5208d0:	mov    edx,eax
  5208d2:	mov    esi,0x3
  5208d7:	mov    rdi,rcx
  5208da:	call   0x7683da
  5208df:	mov    rax,QWORD PTR [rbp-0x48]
  5208e3:	mov    ebx,DWORD PTR [rax+0x192]
  5208e9:	mov    rax,QWORD PTR [rip+0x196dbd8]        # 0x1e8e4c8
  5208f0:	lea    rdi,[rax+0x28]
  5208f4:	call   0x4ce546
  5208f9:	cmp    ebx,eax
  5208fb:	setne  al
  5208fe:	test   al,al
  520900:	je     0x52093d
  520902:	mov    rax,QWORD PTR [rbp-0x138]
  520909:	mov    rax,QWORD PTR [rax+0x40010]
  520910:	mov    BYTE PTR [rax+0x87190],0x0
  520917:	mov    rax,QWORD PTR [rbp-0x138]
  52091e:	mov    rbx,QWORD PTR [rax+0x40010]
  520925:	mov    rax,QWORD PTR [rip+0x196db9c]        # 0x1e8e4c8
  52092c:	lea    rdi,[rax+0x28]
  520930:	call   0x4ce546
  520935:	mov    DWORD PTR [rbx+0x87194],eax
  52093b:	jmp    0x52097a
  52093d:	mov    rax,QWORD PTR [rbp-0x138]
  520944:	mov    rax,QWORD PTR [rax+0x40010]
  52094b:	mov    rdx,QWORD PTR [rbp-0x48]
  52094f:	movzx  edx,BYTE PTR [rdx+0x191]
  520956:	mov    BYTE PTR [rax+0x87190],dl
  52095c:	mov    rax,QWORD PTR [rbp-0x138]
  520963:	mov    rax,QWORD PTR [rax+0x40010]
  52096a:	mov    rdx,QWORD PTR [rbp-0x48]
  52096e:	mov    edx,DWORD PTR [rdx+0x192]
  520974:	mov    DWORD PTR [rax+0x87194],edx
  52097a:	mov    rax,QWORD PTR [rbp-0x138]
  520981:	mov    rax,QWORD PTR [rax+0x40010]
  520988:	add    rax,0x35c
  52098e:	mov    rdi,rax
  520991:	call   0x52c9d2
  520996:	mov    rax,QWORD PTR [rbp-0x58]
  52099a:	mov    DWORD PTR [rax+0x10f8],0x0
  5209a4:	mov    rax,QWORD PTR [rbp-0x58]
  5209a8:	mov    DWORD PTR [rax+0x110c],0x0
  5209b2:	mov    rax,QWORD PTR [rbp-0x148]
  5209b9:	mov    DWORD PTR [rax],0x1
  5209bf:	mov    rax,QWORD PTR [rbp-0x48]
  5209c3:	movzx  eax,BYTE PTR [rax+0x25]
  5209c7:	test   al,al
  5209c9:	je     0x520a1a
  5209cb:	mov    rax,QWORD PTR [rbp-0x58]
  5209cf:	mov    edx,0x1
  5209d4:	mov    esi,0x8
  5209d9:	mov    rdi,rax
  5209dc:	call   0x5a9398
  5209e1:	mov    rax,QWORD PTR [rbp-0x58]
  5209e5:	mov    edx,0x0
  5209ea:	mov    esi,0x4
  5209ef:	mov    rdi,rax
  5209f2:	call   0x5a9398
  5209f7:	mov    rax,QWORD PTR [rbp-0x138]
  5209fe:	mov    rax,QWORD PTR [rax+0x40010]
  520a05:	add    rax,0x5fd0
  520a0b:	mov    esi,0x1
  520a10:	mov    rdi,rax
  520a13:	call   0x52c596
  520a18:	jmp    0x520a86
  520a1a:	mov    rax,QWORD PTR [rbp-0x48]
  520a1e:	movzx  eax,BYTE PTR [rax+0x67]
  520a22:	test   al,al
  520a24:	sete   al
  520a27:	movzx  edx,al
  520a2a:	mov    rax,QWORD PTR [rbp-0x58]
  520a2e:	mov    esi,0x8
  520a33:	mov    rdi,rax
  520a36:	call   0x5a9398
  520a3b:	mov    rax,QWORD PTR [rbp-0x48]
  520a3f:	movzx  eax,BYTE PTR [rax+0x67]
  520a43:	movzx  edx,al
  520a46:	mov    rax,QWORD PTR [rbp-0x58]
  520a4a:	mov    esi,0x4
  520a4f:	mov    rdi,rax
  520a52:	call   0x5a9398
  520a57:	mov    rax,QWORD PTR [rbp-0x48]
  520a5b:	movzx  eax,BYTE PTR [rax+0x67]
  520a5f:	test   al,al
  520a61:	sete   al
  520a64:	movzx  eax,al
  520a67:	mov    rdx,QWORD PTR [rbp-0x138]
  520a6e:	mov    rdx,QWORD PTR [rdx+0x40010]
  520a75:	add    rdx,0x5fd0
  520a7c:	mov    esi,eax
  520a7e:	mov    rdi,rdx
  520a81:	call   0x52c596
  520a86:	mov    rax,QWORD PTR [rbp-0x58]
  520a8a:	add    rax,0x1c0
  520a90:	mov    rdi,rax
  520a93:	call   0x60731c
  520a98:	mov    rax,QWORD PTR [rbp-0x58]
  520a9c:	mov    edx,0x1
  520aa1:	mov    esi,0x100
  520aa6:	mov    rdi,rax
  520aa9:	call   0x5a9398
  520aae:	mov    rax,QWORD PTR [rbp-0x138]
  520ab5:	mov    rax,QWORD PTR [rax+0x40010]
  520abc:	mov    rdx,QWORD PTR [rbp-0x48]
  520ac0:	mov    edx,DWORD PTR [rdx+0x8a]
  520ac6:	mov    DWORD PTR [rax+0x6898],edx
  520acc:	mov    rax,QWORD PTR [rbp-0x138]
  520ad3:	mov    rax,QWORD PTR [rax+0x40010]
  520ada:	mov    rdx,QWORD PTR [rbp-0x48]
  520ade:	mov    edx,DWORD PTR [rdx+0x8e]
  520ae4:	mov    DWORD PTR [rax+0x688c],edx
  520aea:	mov    rax,QWORD PTR [rbp-0x138]
  520af1:	mov    rax,QWORD PTR [rax+0x40010]
  520af8:	mov    rdx,QWORD PTR [rbp-0x48]
  520afc:	movzx  edx,BYTE PTR [rdx+0xa6]
  520b03:	mov    BYTE PTR [rax+0x6890],dl
  520b09:	mov    rax,QWORD PTR [rbp-0x138]
  520b10:	mov    rax,QWORD PTR [rax+0x40010]
  520b17:	mov    rdx,QWORD PTR [rbp-0x48]
  520b1b:	mov    edx,DWORD PTR [rdx+0x92]
  520b21:	mov    DWORD PTR [rax+0x6894],edx
  520b27:	mov    rax,QWORD PTR [rbp-0x138]
  520b2e:	mov    rax,QWORD PTR [rax+0x40010]
  520b35:	mov    rdx,QWORD PTR [rbp-0x48]
  520b39:	movzx  edx,BYTE PTR [rdx+0xa7]
  520b40:	mov    BYTE PTR [rax+0x68bc],dl
  520b46:	mov    rax,QWORD PTR [rbp-0x48]
  520b4a:	lea    rcx,[rax+0x96]
  520b51:	mov    rax,QWORD PTR [rbp-0x138]
  520b58:	mov    rax,QWORD PTR [rax+0x40010]
  520b5f:	add    rax,0x689c
  520b65:	mov    edx,0x20
  520b6a:	mov    rsi,rcx
  520b6d:	mov    rdi,rax
  520b70:	call   0x44bfc8
  520b75:	mov    rax,QWORD PTR [rbp-0x48]
  520b79:	movzx  eax,BYTE PTR [rax+0x68]
  520b7d:	cmp    al,0x2
  520b7f:	jbe    0x520ba2
  520b81:	mov    rax,QWORD PTR [rbp-0x138]
  520b88:	mov    rax,QWORD PTR [rax+0x40010]
  520b8f:	mov    rdx,QWORD PTR [rbp-0x48]
  520b93:	movzx  edx,BYTE PTR [rdx+0x68]
  520b97:	movzx  edx,dl
  520b9a:	mov    DWORD PTR [rax+0x3a8],edx
  520ba0:	jmp    0x520bba
  520ba2:	mov    rax,QWORD PTR [rbp-0x138]
  520ba9:	mov    rax,QWORD PTR [rax+0x40010]
  520bb0:	mov    DWORD PTR [rax+0x3a8],0x2
  520bba:	mov    rax,QWORD PTR [rbp-0x48]
  520bbe:	lea    rdx,[rax+0x26]
  520bc2:	mov    rax,QWORD PTR [rbp-0x138]
  520bc9:	mov    rax,QWORD PTR [rax+0x40010]
  520bd0:	add    rax,0x1a0
  520bd6:	mov    rsi,rdx
  520bd9:	mov    rdi,rax
  520bdc:	call   0x52c978
  520be1:	mov    rax,QWORD PTR [rbp-0x48]
  520be5:	mov    eax,DWORD PTR [rax+0xfa]
  520beb:	movzx  eax,al
  520bee:	mov    rdx,QWORD PTR [rbp-0x138]
  520bf5:	mov    rdx,QWORD PTR [rdx+0x40010]
  520bfc:	add    rdx,0x1a0
  520c03:	mov    esi,eax
  520c05:	mov    rdi,rdx
  520c08:	call   0x52c9a2
  520c0d:	mov    rax,QWORD PTR [rbp-0x48]
  520c11:	movzx  eax,BYTE PTR [rax+0x26]
  520c15:	test   al,al
  520c17:	je     0x520c2b
  520c19:	mov    rax,QWORD PTR [rbp-0x48]
  520c1d:	add    rax,0x26
  520c21:	mov    rdi,rax
  520c24:	call   0xf566e9
  520c29:	jmp    0x520c30
  520c2b:	mov    eax,0x0
  520c30:	mov    rdx,QWORD PTR [rbp-0x58]
  520c34:	mov    DWORD PTR [rdx+0x16c],eax
  520c3a:	mov    rax,QWORD PTR [rbp-0x138]
  520c41:	mov    rax,QWORD PTR [rax+0x40010]
  520c48:	mov    rdi,rax
  520c4b:	call   0x4b9edc
  520c50:	mov    esi,eax
  520c52:	mov    rax,QWORD PTR [rip+0x19689bf]        # 0x1e89618
  520c59:	mov    rdi,rax
  520c5c:	call   0x838f4e
  520c61:	mov    rax,QWORD PTR [rbp-0x48]
  520c65:	movzx  eax,BYTE PTR [rax+0x190]
  520c6c:	movzx  eax,al
  520c6f:	mov    rdx,QWORD PTR [rbp-0x138]
  520c76:	mov    rdx,QWORD PTR [rdx+0x40010]
  520c7d:	add    rdx,0x87328
  520c84:	mov    esi,eax
  520c86:	mov    rdi,rdx
  520c89:	call   0x8f4d3a
  520c8e:	mov    rax,QWORD PTR [rbp-0x48]
  520c92:	movzx  eax,WORD PTR [rax+0x18e]
  520c99:	movzx  eax,ax
  520c9c:	mov    rdx,QWORD PTR [rbp-0x138]
  520ca3:	mov    rdx,QWORD PTR [rdx+0x40010]
  520caa:	add    rdx,0x87328
  520cb1:	mov    esi,eax
  520cb3:	mov    rdi,rdx
  520cb6:	call   0x8f4d6e
  520cbb:	mov    rax,QWORD PTR [rbp-0x48]
  520cbf:	movzx  eax,WORD PTR [rax+0x1a2]
  520cc6:	movzx  eax,ax
  520cc9:	mov    rdx,QWORD PTR [rbp-0x138]
  520cd0:	mov    rdx,QWORD PTR [rdx+0x40010]
  520cd7:	add    rdx,0x87328
  520cde:	mov    esi,eax
  520ce0:	mov    rdi,rdx
  520ce3:	call   0x8f4de0
  520ce8:	mov    rax,QWORD PTR [rbp-0x48]
  520cec:	movzx  eax,BYTE PTR [rax+0x1a4]
  520cf3:	movzx  eax,al
  520cf6:	mov    rdx,QWORD PTR [rbp-0x138]
  520cfd:	mov    rdx,QWORD PTR [rdx+0x40010]
  520d04:	add    rdx,0x87328
  520d0b:	mov    esi,eax
  520d0d:	mov    rdi,rdx
  520d10:	call   0x8f6cfe
  520d15:	mov    rax,QWORD PTR [rbp-0x48]
  520d19:	movzx  eax,BYTE PTR [rax+0x1a7]
  520d20:	movzx  eax,al
  520d23:	mov    rdx,QWORD PTR [rbp-0x138]
  520d2a:	mov    rdx,QWORD PTR [rdx+0x40010]
  520d31:	add    rdx,0x87328
  520d38:	mov    esi,eax
  520d3a:	mov    rdi,rdx
  520d3d:	call   0x8f7330
  520d42:	mov    rax,QWORD PTR [rbp-0x48]
  520d46:	movzx  eax,WORD PTR [rax+0x1a5]
  520d4d:	movzx  eax,ax
  520d50:	mov    rdx,QWORD PTR [rbp-0x138]
  520d57:	mov    rdx,QWORD PTR [rdx+0x40010]
  520d5e:	add    rdx,0x87328
  520d65:	mov    esi,eax
  520d67:	mov    rdi,rdx
  520d6a:	call   0x8f7364
  520d6f:	mov    eax,0x1
  520d74:	add    rsp,0x168
  520d7b:	pop    rbx
  520d7c:	leave
  520d7d:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-67b9ec.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000067b9ec <.data+0x27b9ec>:
  67b9ec:	push   rbp
  67b9ed:	mov    rbp,rsp
  67b9f0:	sub    rsp,0x20
  67b9f4:	mov    QWORD PTR [rbp-0x18],rdi
  67b9f8:	mov    DWORD PTR [rbp-0x1c],esi
  67b9fb:	cmp    DWORD PTR [rbp-0x1c],0x0
  67b9ff:	jle    0x67ba0a
  67ba01:	cmp    DWORD PTR [rbp-0x1c],0x707
  67ba08:	jle    0x67ba11
  67ba0a:	mov    eax,0x0
  67ba0f:	jmp    0x67ba69
  67ba11:	mov    rax,QWORD PTR [rip+0x1812ab0]        # 0x1e8e4c8
  67ba18:	mov    rax,QWORD PTR [rax+0x12a9e0]
  67ba1f:	mov    edx,DWORD PTR [rbp-0x1c]
  67ba22:	mov    esi,edx
  67ba24:	mov    rdi,rax
  67ba27:	call   0x4d4f3c
  67ba2c:	mov    QWORD PTR [rbp-0x8],rax
  67ba30:	cmp    QWORD PTR [rbp-0x8],0x0
  67ba35:	je     0x67ba4f
  67ba37:	mov    rax,QWORD PTR [rbp-0x8]
  67ba3b:	mov    rdi,rax
  67ba3e:	call   0x4ddfec
  67ba43:	test   rax,rax
  67ba46:	je     0x67ba4f
  67ba48:	mov    eax,0x1
  67ba4d:	jmp    0x67ba54
  67ba4f:	mov    eax,0x0
  67ba54:	test   al,al
  67ba56:	je     0x67ba64
  67ba58:	mov    rax,QWORD PTR [rbp-0x8]
  67ba5c:	add    rax,0x47120
  67ba62:	jmp    0x67ba69
  67ba64:	mov    eax,0x0
  67ba69:	leave
  67ba6a:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-6a6200.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006a6200 <.data+0x2a6200>:
  6a6200:	push   rbp
  6a6201:	mov    rbp,rsp
  6a6204:	push   r12
  6a6206:	push   rbx
  6a6207:	sub    rsp,0x3e0
  6a620e:	mov    QWORD PTR [rbp-0x3c8],rdi
  6a6215:	mov    QWORD PTR [rbp-0x3d0],rsi
  6a621c:	mov    DWORD PTR [rbp-0x3d4],edx
  6a6222:	mov    DWORD PTR [rbp-0x3d8],ecx
  6a6228:	cmp    DWORD PTR [rbp-0x3d8],0x1
  6a622f:	jle    0x6a7135
  6a6235:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a623c:	mov    rax,QWORD PTR [rax]
  6a623f:	add    rax,0x48
  6a6243:	mov    rbx,QWORD PTR [rax]
  6a6246:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a624c:	movsxd rdx,eax
  6a624f:	mov    rax,rdx
  6a6252:	shl    rax,0x2
  6a6256:	add    rax,rdx
  6a6259:	add    rax,rax
  6a625c:	add    rax,rdx
  6a625f:	shl    rax,0x5
  6a6263:	add    rax,0x94
  6a6269:	add    rax,QWORD PTR [rbp-0x3c8]
  6a6270:	lea    rdx,[rax+0x8]
  6a6274:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a627a:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6281:	mov    r9d,0x1
  6a6287:	mov    r8,rdx
  6a628a:	mov    ecx,0x0
  6a628f:	lea    rdx,[rip+0xd0e09a]        # 0x13b4330
  6a6296:	mov    rdi,rax
  6a6299:	call   rbx
  6a629b:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a62a2:	mov    rax,QWORD PTR [rax]
  6a62a5:	add    rax,0x48
  6a62a9:	mov    rbx,QWORD PTR [rax]
  6a62ac:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a62b2:	movsxd rdx,eax
  6a62b5:	mov    rax,rdx
  6a62b8:	shl    rax,0x2
  6a62bc:	add    rax,rdx
  6a62bf:	add    rax,rax
  6a62c2:	add    rax,rdx
  6a62c5:	shl    rax,0x5
  6a62c9:	add    rax,0x9c
  6a62cf:	add    rax,QWORD PTR [rbp-0x3c8]
  6a62d6:	lea    rdx,[rax+0x8]
  6a62da:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a62e0:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a62e7:	mov    r9d,0x1
  6a62ed:	mov    r8,rdx
  6a62f0:	mov    ecx,0x0
  6a62f5:	lea    rdx,[rip+0xd0e040]        # 0x13b433c
  6a62fc:	mov    rdi,rax
  6a62ff:	call   rbx
  6a6301:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6308:	mov    rax,QWORD PTR [rax]
  6a630b:	add    rax,0x48
  6a630f:	mov    rbx,QWORD PTR [rax]
  6a6312:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6318:	movsxd rdx,eax
  6a631b:	mov    rax,rdx
  6a631e:	shl    rax,0x2
  6a6322:	add    rax,rdx
  6a6325:	add    rax,rax
  6a6328:	add    rax,rdx
  6a632b:	shl    rax,0x5
  6a632f:	add    rax,0xd0
  6a6335:	add    rax,QWORD PTR [rbp-0x3c8]
  6a633c:	lea    rdx,[rax+0x8]
  6a6340:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6346:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a634d:	mov    r9d,0x1
  6a6353:	mov    r8,rdx
  6a6356:	mov    ecx,0x0
  6a635b:	lea    rdx,[rip+0xd0dfe3]        # 0x13b4345
  6a6362:	mov    rdi,rax
  6a6365:	call   rbx
  6a6367:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a636e:	mov    rax,QWORD PTR [rax]
  6a6371:	add    rax,0x48
  6a6375:	mov    rbx,QWORD PTR [rax]
  6a6378:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a637e:	movsxd rdx,eax
  6a6381:	mov    rax,rdx
  6a6384:	shl    rax,0x2
  6a6388:	add    rax,rdx
  6a638b:	add    rax,rax
  6a638e:	add    rax,rdx
  6a6391:	shl    rax,0x5
  6a6395:	add    rax,0xc8
  6a639b:	add    rax,QWORD PTR [rbp-0x3c8]
  6a63a2:	lea    rdx,[rax+0x8]
  6a63a6:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a63ac:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a63b3:	mov    r9d,0x1
  6a63b9:	mov    r8,rdx
  6a63bc:	mov    ecx,0x64
  6a63c1:	lea    rdx,[rip+0xd0df87]        # 0x13b434f
  6a63c8:	mov    rdi,rax
  6a63cb:	call   rbx
  6a63cd:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a63d4:	mov    rax,QWORD PTR [rax]
  6a63d7:	add    rax,0x48
  6a63db:	mov    rbx,QWORD PTR [rax]
  6a63de:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a63e4:	movsxd rdx,eax
  6a63e7:	mov    rax,rdx
  6a63ea:	shl    rax,0x2
  6a63ee:	add    rax,rdx
  6a63f1:	add    rax,rax
  6a63f4:	add    rax,rdx
  6a63f7:	shl    rax,0x5
  6a63fb:	add    rax,0xd4
  6a6401:	add    rax,QWORD PTR [rbp-0x3c8]
  6a6408:	lea    rdx,[rax+0x8]
  6a640c:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6412:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6419:	mov    r9d,0x1
  6a641f:	mov    r8,rdx
  6a6422:	mov    ecx,0x0
  6a6427:	lea    rdx,[rip+0xd0df2c]        # 0x13b435a
  6a642e:	mov    rdi,rax
  6a6431:	call   rbx
  6a6433:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a643a:	mov    rax,QWORD PTR [rax]
  6a643d:	add    rax,0x48
  6a6441:	mov    rbx,QWORD PTR [rax]
  6a6444:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a644a:	movsxd rdx,eax
  6a644d:	mov    rax,rdx
  6a6450:	shl    rax,0x2
  6a6454:	add    rax,rdx
  6a6457:	add    rax,rax
  6a645a:	add    rax,rdx
  6a645d:	shl    rax,0x5
  6a6461:	add    rax,0xcc
  6a6467:	add    rax,QWORD PTR [rbp-0x3c8]
  6a646e:	lea    rdx,[rax+0x8]
  6a6472:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6478:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a647f:	mov    r9d,0x1
  6a6485:	mov    r8,rdx
  6a6488:	mov    ecx,0x64
  6a648d:	lea    rdx,[rip+0xd0ded3]        # 0x13b4367
  6a6494:	mov    rdi,rax
  6a6497:	call   rbx
  6a6499:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a64a0:	mov    rax,QWORD PTR [rax]
  6a64a3:	add    rax,0x48
  6a64a7:	mov    rbx,QWORD PTR [rax]
  6a64aa:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a64b0:	movsxd rdx,eax
  6a64b3:	mov    rax,rdx
  6a64b6:	shl    rax,0x2
  6a64ba:	add    rax,rdx
  6a64bd:	add    rax,rax
  6a64c0:	add    rax,rdx
  6a64c3:	shl    rax,0x5
  6a64c7:	add    rax,0xe4
  6a64cd:	add    rax,QWORD PTR [rbp-0x3c8]
  6a64d4:	lea    rdx,[rax+0x8]
  6a64d8:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a64de:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a64e5:	mov    r9d,0x1
  6a64eb:	mov    r8,rdx
  6a64ee:	mov    ecx,0x0
  6a64f3:	lea    rdx,[rip+0xd0de7b]        # 0x13b4375
  6a64fa:	mov    rdi,rax
  6a64fd:	call   rbx
  6a64ff:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6506:	mov    rax,QWORD PTR [rax]
  6a6509:	add    rax,0x48
  6a650d:	mov    rbx,QWORD PTR [rax]
  6a6510:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6516:	movsxd rdx,eax
  6a6519:	mov    rax,rdx
  6a651c:	shl    rax,0x2
  6a6520:	add    rax,rdx
  6a6523:	add    rax,rax
  6a6526:	add    rax,rdx
  6a6529:	shl    rax,0x5
  6a652d:	add    rax,0x18c
  6a6533:	add    rax,QWORD PTR [rbp-0x3c8]
  6a653a:	lea    rdx,[rax+0x8]
  6a653e:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6544:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a654b:	mov    r9d,0x1
  6a6551:	mov    r8,rdx
  6a6554:	mov    ecx,0x0
  6a6559:	lea    rdx,[rip+0xd0de27]        # 0x13b4387
  6a6560:	mov    rdi,rax
  6a6563:	call   rbx
  6a6565:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a656c:	mov    rax,QWORD PTR [rax]
  6a656f:	add    rax,0x48
  6a6573:	mov    rbx,QWORD PTR [rax]
  6a6576:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a657c:	movsxd rdx,eax
  6a657f:	mov    rax,rdx
  6a6582:	shl    rax,0x2
  6a6586:	add    rax,rdx
  6a6589:	add    rax,rax
  6a658c:	add    rax,rdx
  6a658f:	shl    rax,0x5
  6a6593:	add    rax,0x190
  6a6599:	add    rax,QWORD PTR [rbp-0x3c8]
  6a65a0:	lea    rdx,[rax+0x8]
  6a65a4:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a65aa:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a65b1:	mov    r9d,0x1
  6a65b7:	mov    r8,rdx
  6a65ba:	mov    ecx,0x0
  6a65bf:	lea    rdx,[rip+0xd0ddcb]        # 0x13b4391
  6a65c6:	mov    rdi,rax
  6a65c9:	call   rbx
  6a65cb:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a65d2:	mov    rax,QWORD PTR [rax]
  6a65d5:	add    rax,0x48
  6a65d9:	mov    rbx,QWORD PTR [rax]
  6a65dc:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a65e2:	movsxd rdx,eax
  6a65e5:	mov    rax,rdx
  6a65e8:	shl    rax,0x2
  6a65ec:	add    rax,rdx
  6a65ef:	add    rax,rax
  6a65f2:	add    rax,rdx
  6a65f5:	shl    rax,0x5
  6a65f9:	add    rax,0x194
  6a65ff:	add    rax,QWORD PTR [rbp-0x3c8]
  6a6606:	lea    rdx,[rax+0x8]
  6a660a:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6610:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6617:	mov    r9d,0x1
  6a661d:	mov    r8,rdx
  6a6620:	mov    ecx,0x0
  6a6625:	lea    rdx,[rip+0xd0dd78]        # 0x13b43a4
  6a662c:	mov    rdi,rax
  6a662f:	call   rbx
  6a6631:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6638:	mov    rax,QWORD PTR [rax]
  6a663b:	add    rax,0x48
  6a663f:	mov    rbx,QWORD PTR [rax]
  6a6642:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6648:	movsxd rdx,eax
  6a664b:	mov    rax,rdx
  6a664e:	shl    rax,0x2
  6a6652:	add    rax,rdx
  6a6655:	add    rax,rax
  6a6658:	add    rax,rdx
  6a665b:	add    rax,0x1
  6a665f:	shl    rax,0x5
  6a6663:	add    rax,0x90
  6a6669:	add    rax,QWORD PTR [rbp-0x3c8]
  6a6670:	lea    rdx,[rax+0x8]
  6a6674:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a667a:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6681:	mov    r9d,0x1
  6a6687:	mov    r8,rdx
  6a668a:	mov    ecx,0x0
  6a668f:	lea    rdx,[rip+0xd0dd1d]        # 0x13b43b3
  6a6696:	mov    rdi,rax
  6a6699:	call   rbx
  6a669b:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a66a1:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a66a8:	movsxd rdx,eax
  6a66ab:	mov    rax,rdx
  6a66ae:	shl    rax,0x2
  6a66b2:	add    rax,rdx
  6a66b5:	add    rax,rax
  6a66b8:	add    rax,rdx
  6a66bb:	shl    rax,0x5
  6a66bf:	lea    rax,[rcx+rax*1]
  6a66c3:	add    rax,0xa0
  6a66c9:	mov    DWORD PTR [rax+0x8],0x0
  6a66d0:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a66d6:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a66dd:	movsxd rdx,eax
  6a66e0:	mov    rax,rdx
  6a66e3:	shl    rax,0x2
  6a66e7:	add    rax,rdx
  6a66ea:	add    rax,rax
  6a66ed:	add    rax,rdx
  6a66f0:	shl    rax,0x5
  6a66f4:	lea    rax,[rcx+rax*1]
  6a66f8:	add    rax,0xa4
  6a66fe:	mov    DWORD PTR [rax+0x8],0x0
  6a6705:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a670c:	mov    rax,QWORD PTR [rax]
  6a670f:	add    rax,0x30
  6a6713:	mov    rax,QWORD PTR [rax]
  6a6716:	lea    rdx,[rbp-0x40]
  6a671a:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6720:	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a6727:	mov    DWORD PTR [rsp],0x1
  6a672e:	mov    r9d,0x8
  6a6734:	mov    r8,rdx
  6a6737:	lea    rcx,[rip+0xd0dc80]        # 0x13b43be
  6a673e:	lea    rdx,[rip+0xd0dc7a]        # 0x13b43bf
  6a6745:	mov    rdi,rbx
  6a6748:	call   rax
  6a674a:	lea    rax,[rbp-0x40]
  6a674e:	lea    rsi,[rip+0xd0dc77]        # 0x13b43cc
  6a6755:	mov    rdi,rax
  6a6758:	call   0x44b208
  6a675d:	mov    QWORD PTR [rbp-0x38],rax
  6a6761:	cmp    QWORD PTR [rbp-0x38],0x0
  6a6766:	setne  al
  6a6769:	test   al,al
  6a676b:	je     0x6a6878
  6a6771:	mov    r12d,DWORD PTR [rbp-0x3d4]
  6a6778:	mov    rax,QWORD PTR [rbp-0x38]
  6a677c:	mov    rdi,rax
  6a677f:	call   0x44b298
  6a6784:	mov    ecx,eax
  6a6786:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a678d:	movsxd rdx,r12d
  6a6790:	mov    rax,rdx
  6a6793:	shl    rax,0x2
  6a6797:	add    rax,rdx
  6a679a:	add    rax,rax
  6a679d:	add    rax,rdx
  6a67a0:	shl    rax,0x5
  6a67a4:	lea    rax,[rbx+rax*1]
  6a67a8:	add    rax,0xa0
  6a67ae:	mov    DWORD PTR [rax+0x8],ecx
  6a67b1:	lea    rsi,[rip+0xd0dc14]        # 0x13b43cc
  6a67b8:	mov    edi,0x0
  6a67bd:	call   0x44b208
  6a67c2:	mov    QWORD PTR [rbp-0x38],rax
  6a67c6:	cmp    QWORD PTR [rbp-0x38],0x0
  6a67cb:	setne  al
  6a67ce:	test   al,al
  6a67d0:	je     0x6a6878
  6a67d6:	mov    esi,DWORD PTR [rbp-0x3d4]
  6a67dc:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a67e2:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a67e9:	movsxd rdx,eax
  6a67ec:	mov    rax,rdx
  6a67ef:	shl    rax,0x2
  6a67f3:	add    rax,rdx
  6a67f6:	add    rax,rax
  6a67f9:	add    rax,rdx
  6a67fc:	shl    rax,0x5
  6a6800:	lea    rax,[rcx+rax*1]
  6a6804:	add    rax,0xa0
  6a680a:	mov    ecx,DWORD PTR [rax+0x8]
  6a680d:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a6814:	movsxd rdx,esi
  6a6817:	mov    rax,rdx
  6a681a:	shl    rax,0x2
  6a681e:	add    rax,rdx
  6a6821:	add    rax,rax
  6a6824:	add    rax,rdx
  6a6827:	shl    rax,0x5
  6a682b:	lea    rax,[rbx+rax*1]
  6a682f:	add    rax,0xa4
  6a6835:	mov    DWORD PTR [rax+0x8],ecx
  6a6838:	mov    r12d,DWORD PTR [rbp-0x3d4]
  6a683f:	mov    rax,QWORD PTR [rbp-0x38]
  6a6843:	mov    rdi,rax
  6a6846:	call   0x44b298
  6a684b:	mov    ecx,eax
  6a684d:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a6854:	movsxd rdx,r12d
  6a6857:	mov    rax,rdx
  6a685a:	shl    rax,0x2
  6a685e:	add    rax,rdx
  6a6861:	add    rax,rax
  6a6864:	add    rax,rdx
  6a6867:	shl    rax,0x5
  6a686b:	lea    rax,[rbx+rax*1]
  6a686f:	add    rax,0xa0
  6a6875:	mov    DWORD PTR [rax+0x8],ecx
  6a6878:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a687e:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6885:	movsxd rdx,eax
  6a6888:	mov    rax,rdx
  6a688b:	shl    rax,0x2
  6a688f:	add    rax,rdx
  6a6892:	add    rax,rax
  6a6895:	add    rax,rdx
  6a6898:	shl    rax,0x5
  6a689c:	lea    rax,[rcx+rax*1]
  6a68a0:	add    rax,0x100
  6a68a6:	mov    DWORD PTR [rax+0x8],0xffffffff
  6a68ad:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a68b3:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a68ba:	movsxd rdx,eax
  6a68bd:	mov    rax,rdx
  6a68c0:	shl    rax,0x2
  6a68c4:	add    rax,rdx
  6a68c7:	add    rax,rax
  6a68ca:	add    rax,rdx
  6a68cd:	shl    rax,0x5
  6a68d1:	lea    rax,[rcx+rax*1]
  6a68d5:	add    rax,0x104
  6a68db:	mov    DWORD PTR [rax+0x8],0xffffffff
  6a68e2:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a68e8:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a68ef:	movsxd rdx,eax
  6a68f2:	mov    rax,rdx
  6a68f5:	shl    rax,0x2
  6a68f9:	add    rax,rdx
  6a68fc:	add    rax,rax
  6a68ff:	add    rax,rdx
  6a6902:	shl    rax,0x5
  6a6906:	lea    rax,[rcx+rax*1]
  6a690a:	add    rax,0x108
  6a6910:	mov    DWORD PTR [rax+0x8],0xffffffff
  6a6917:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a691d:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6924:	movsxd rdx,eax
  6a6927:	mov    rax,rdx
  6a692a:	shl    rax,0x2
  6a692e:	add    rax,rdx
  6a6931:	add    rax,rax
  6a6934:	add    rax,rdx
  6a6937:	shl    rax,0x5
  6a693b:	lea    rax,[rcx+rax*1]
  6a693f:	add    rax,0x110
  6a6945:	mov    DWORD PTR [rax+0x8],0xffffffff
  6a694c:	mov    DWORD PTR [rbp-0x24],0x1
  6a6953:	jmp    0x6a6be1
  6a6958:	mov    edx,DWORD PTR [rbp-0x24]
  6a695b:	lea    rax,[rbp-0x50]
  6a695f:	lea    rsi,[rip+0xd0da68]        # 0x13b43ce
  6a6966:	mov    rdi,rax
  6a6969:	mov    eax,0x0
  6a696e:	call   0x44bfb8
  6a6973:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a697a:	mov    rax,QWORD PTR [rax]
  6a697d:	add    rax,0x30
  6a6981:	mov    rax,QWORD PTR [rax]
  6a6984:	lea    rcx,[rbp-0x3c0]
  6a698b:	lea    rdx,[rbp-0x50]
  6a698f:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6995:	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a699c:	mov    DWORD PTR [rsp],0x1
  6a69a3:	mov    r9d,0x20
  6a69a9:	mov    r8,rcx
  6a69ac:	lea    rcx,[rip+0xd0da0b]        # 0x13b43be
  6a69b3:	mov    rdi,rbx
  6a69b6:	call   rax
  6a69b8:	movzx  eax,BYTE PTR [rbp-0x3c0]
  6a69bf:	test   al,al
  6a69c1:	je     0x6a6bdc
  6a69c7:	mov    edx,DWORD PTR [rbp-0x24]
  6a69ca:	lea    rax,[rbp-0x50]
  6a69ce:	lea    rsi,[rip+0xd0da09]        # 0x13b43de
  6a69d5:	mov    rdi,rax
  6a69d8:	mov    eax,0x0
  6a69dd:	call   0x44bfb8
  6a69e2:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a69e9:	mov    rax,QWORD PTR [rax]
  6a69ec:	add    rax,0x48
  6a69f0:	mov    rax,QWORD PTR [rax]
  6a69f3:	lea    rcx,[rbp-0x54]
  6a69f7:	lea    rdx,[rbp-0x50]
  6a69fb:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6a01:	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a6a08:	mov    r9d,0x1
  6a6a0e:	mov    r8,rcx
  6a6a11:	mov    ecx,0x0
  6a6a16:	mov    rdi,rbx
  6a6a19:	call   rax
  6a6a1b:	mov    DWORD PTR [rbp-0x20],0x0
  6a6a22:	jmp    0x6a6a98
  6a6a24:	mov    eax,DWORD PTR [rbp-0x20]
  6a6a27:	cdqe
  6a6a29:	mov    rdx,rax
  6a6a2c:	shl    rdx,0x5
  6a6a30:	lea    rax,[rip+0xd0e009]        # 0x13b4a40
  6a6a37:	lea    rax,[rdx+rax*1]
  6a6a3b:	mov    rdx,rax
  6a6a3e:	lea    rax,[rbp-0x3c0]
  6a6a45:	mov    rsi,rdx
  6a6a48:	mov    rdi,rax
  6a6a4b:	call   0x44bc18
  6a6a50:	test   eax,eax
  6a6a52:	jne    0x6a6a94
  6a6a54:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6a5a:	mov    edx,DWORD PTR [rbp-0x20]
  6a6a5d:	add    edx,0x1
  6a6a60:	mov    ebx,DWORD PTR [rbp-0x54]
  6a6a63:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6a6a:	movsxd rsi,edx
  6a6a6d:	movsxd rdx,eax
  6a6a70:	mov    rax,rdx
  6a6a73:	shl    rax,0x2
  6a6a77:	add    rax,rdx
  6a6a7a:	add    rax,rax
  6a6a7d:	add    rax,rdx
  6a6a80:	shl    rax,0x3
  6a6a84:	add    rax,rsi
  6a6a87:	add    rax,0x24
  6a6a8b:	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6a8f:	jmp    0x6a6bdd
  6a6a94:	add    DWORD PTR [rbp-0x20],0x1
  6a6a98:	cmp    DWORD PTR [rbp-0x20],0x17
  6a6a9c:	setle  al
  6a6a9f:	test   al,al
  6a6aa1:	jne    0x6a6a24
  6a6aa3:	mov    DWORD PTR [rbp-0x20],0x0
  6a6aaa:	jmp    0x6a6b20
  6a6aac:	mov    eax,DWORD PTR [rbp-0x20]
  6a6aaf:	cdqe
  6a6ab1:	mov    rdx,rax
  6a6ab4:	shl    rdx,0x5
  6a6ab8:	lea    rax,[rip+0xd0e281]        # 0x13b4d40
  6a6abf:	lea    rax,[rdx+rax*1]
  6a6ac3:	mov    rdx,rax
  6a6ac6:	lea    rax,[rbp-0x3c0]
  6a6acd:	mov    rsi,rdx
  6a6ad0:	mov    rdi,rax
  6a6ad3:	call   0x44bc18
  6a6ad8:	test   eax,eax
  6a6ada:	jne    0x6a6b1c
  6a6adc:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6ae2:	mov    edx,DWORD PTR [rbp-0x20]
  6a6ae5:	add    edx,0x19
  6a6ae8:	mov    ebx,DWORD PTR [rbp-0x54]
  6a6aeb:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6af2:	movsxd rsi,edx
  6a6af5:	movsxd rdx,eax
  6a6af8:	mov    rax,rdx
  6a6afb:	shl    rax,0x2
  6a6aff:	add    rax,rdx
  6a6b02:	add    rax,rax
  6a6b05:	add    rax,rdx
  6a6b08:	shl    rax,0x3
  6a6b0c:	add    rax,rsi
  6a6b0f:	add    rax,0x24
  6a6b13:	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6b17:	jmp    0x6a6bdd
  6a6b1c:	add    DWORD PTR [rbp-0x20],0x1
  6a6b20:	cmp    DWORD PTR [rbp-0x20],0x25
  6a6b24:	setle  al
  6a6b27:	test   al,al
  6a6b29:	jne    0x6a6aac
  6a6b2b:	mov    DWORD PTR [rbp-0x20],0x0
  6a6b32:	jmp    0x6a6bcb
  6a6b37:	mov    eax,DWORD PTR [rbp-0x20]
  6a6b3a:	cdqe
  6a6b3c:	mov    rdx,rax
  6a6b3f:	shl    rdx,0x6
  6a6b43:	lea    rax,[rip+0xd0e6b6]        # 0x13b5200
  6a6b4a:	lea    rax,[rdx+rax*1]
  6a6b4e:	mov    rdx,rax
  6a6b51:	lea    rax,[rbp-0x3c0]
  6a6b58:	mov    rsi,rdx
  6a6b5b:	mov    rdi,rax
  6a6b5e:	call   0x44bc18
  6a6b63:	test   eax,eax
  6a6b65:	jne    0x6a6bc7
  6a6b67:	cmp    DWORD PTR [rbp-0x20],0xc
  6a6b6b:	jle    0x6a6b8a
  6a6b6d:	cmp    DWORD PTR [rbp-0x20],0x18
  6a6b71:	jg     0x6a6b8a
  6a6b73:	mov    eax,DWORD PTR [rbp-0x20]
  6a6b76:	sub    eax,0xd
  6a6b79:	mov    rdx,QWORD PTR [rbp-0x3c8]
  6a6b80:	cdqe
  6a6b82:	mov    BYTE PTR [rdx+rax*1+0x1d78],0x1
  6a6b8a:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6b90:	mov    edx,DWORD PTR [rbp-0x20]
  6a6b93:	add    edx,0x3f
  6a6b96:	mov    ebx,DWORD PTR [rbp-0x54]
  6a6b99:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6ba0:	movsxd rsi,edx
  6a6ba3:	movsxd rdx,eax
  6a6ba6:	mov    rax,rdx
  6a6ba9:	shl    rax,0x2
  6a6bad:	add    rax,rdx
  6a6bb0:	add    rax,rax
  6a6bb3:	add    rax,rdx
  6a6bb6:	shl    rax,0x3
  6a6bba:	add    rax,rsi
  6a6bbd:	add    rax,0x24
  6a6bc1:	mov    DWORD PTR [rcx+rax*4+0x8],ebx
  6a6bc5:	jmp    0x6a6bdd
  6a6bc7:	add    DWORD PTR [rbp-0x20],0x1
  6a6bcb:	cmp    DWORD PTR [rbp-0x20],0x18
  6a6bcf:	setle  al
  6a6bd2:	test   al,al
  6a6bd4:	jne    0x6a6b37
  6a6bda:	jmp    0x6a6bdd
  6a6bdc:	nop
  6a6bdd:	add    DWORD PTR [rbp-0x24],0x1
  6a6be1:	cmp    DWORD PTR [rbp-0x24],0x14
  6a6be5:	setle  al
  6a6be8:	test   al,al
  6a6bea:	jne    0x6a6958
  6a6bf0:	mov    QWORD PTR [rbp-0x160],0x0
  6a6bfb:	lea    rdx,[rbp-0x158]
  6a6c02:	mov    eax,0x0
  6a6c07:	mov    ecx,0x1f
  6a6c0c:	mov    rdi,rdx
  6a6c0f:	rep stos QWORD PTR es:[rdi],rax
  6a6c12:	mov    rdx,rdi
  6a6c15:	mov    DWORD PTR [rdx],eax
  6a6c17:	add    rdx,0x4
  6a6c1b:	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6c22:	mov    rax,QWORD PTR [rax]
  6a6c25:	add    rax,0x30
  6a6c29:	mov    rax,QWORD PTR [rax]
  6a6c2c:	lea    rdx,[rbp-0x160]
  6a6c33:	mov    esi,DWORD PTR [rbp-0x3d8]
  6a6c39:	mov    rbx,QWORD PTR [rbp-0x3d0]
  6a6c40:	mov    DWORD PTR [rsp],0x1
  6a6c47:	mov    r9d,0x104
  6a6c4d:	mov    r8,rdx
  6a6c50:	lea    rcx,[rip+0xd0d767]        # 0x13b43be
  6a6c57:	lea    rdx,[rip+0xd0d78f]        # 0x13b43ed
  6a6c5e:	mov    rdi,rbx
  6a6c61:	call   rax
  6a6c63:	movzx  eax,BYTE PTR [rbp-0x160]
  6a6c6a:	test   al,al
  6a6c6c:	je     0x6a7138
  6a6c72:	mov    QWORD PTR [rbp-0x30],0x0
  6a6c7a:	lea    rax,[rbp-0x160]
  6a6c81:	mov    rsi,rax
  6a6c84:	mov    rax,QWORD PTR [rip+0x17e6615]        # 0x1e8d2a0
  6a6c8b:	mov    rdi,rax
  6a6c8e:	call   0x6f648c
  6a6c93:	mov    QWORD PTR [rbp-0x30],rax
  6a6c97:	cmp    QWORD PTR [rbp-0x30],0x0
  6a6c9c:	jne    0x6a6cdf
  6a6c9e:	mov    rax,QWORD PTR [rbp-0x3c8]
  6a6ca5:	mov    eax,DWORD PTR [rax+0x8]
  6a6ca8:	mov    esi,eax
  6a6caa:	mov    rax,QWORD PTR [rip+0x17e6c6f]        # 0x1e8d920
  6a6cb1:	mov    rdi,rax
  6a6cb4:	call   0x5d733c
  6a6cb9:	mov    rdx,rax
  6a6cbc:	mov    rax,QWORD PTR [rip+0x17e64fd]        # 0x1e8d1c0
  6a6cc3:	lea    rax,[rax+0x35200]
  6a6cca:	mov    rsi,rdx
  6a6ccd:	mov    rdi,rax
  6a6cd0:	mov    eax,0x0
  6a6cd5:	call   0x44ae68
  6a6cda:	jmp    0x6a7139
  6a6cdf:	mov    DWORD PTR [rbp-0x1c],0x0
  6a6ce6:	jmp    0x6a6f6f
  6a6ceb:	mov    DWORD PTR [rbp-0x18],0x1
  6a6cf2:	mov    DWORD PTR [rbp-0x58],0x0
  6a6cf9:	lea    rdx,[rbp-0x58]
  6a6cfd:	mov    rax,QWORD PTR [rbp-0x30]
  6a6d01:	mov    rsi,rdx
  6a6d04:	mov    rdi,rax
  6a6d07:	call   0xf6794e
  6a6d0c:	mov    rax,QWORD PTR [rbp-0x30]
  6a6d10:	mov    rax,QWORD PTR [rax]
  6a6d13:	add    rax,0x38
  6a6d17:	mov    rbx,QWORD PTR [rax]
  6a6d1a:	mov    eax,DWORD PTR [rbp-0x1c]
  6a6d1d:	cdqe
  6a6d1f:	mov    rdx,rax
  6a6d22:	shl    rdx,0x5
  6a6d26:	lea    rax,[rip+0xd0dc53]        # 0x13b4980
  6a6d2d:	lea    rax,[rdx+rax*1]
  6a6d31:	mov    rcx,rax
  6a6d34:	mov    esi,DWORD PTR [rbp-0x18]
  6a6d37:	mov    rax,QWORD PTR [rbp-0x30]
  6a6d3b:	mov    edx,DWORD PTR [rbp-0x3d4]
  6a6d41:	mov    DWORD PTR [rsp],edx
  6a6d44:	mov    r9d,esi
  6a6d47:	mov    r8,rcx
  6a6d4a:	lea    rcx,[rip+0xd0d6a9]        # 0x13b43fa
  6a6d51:	mov    edx,0x1
  6a6d56:	lea    rsi,[rip+0xd0d6a1]        # 0x13b43fe
  6a6d5d:	mov    rdi,rax
  6a6d60:	mov    eax,0x0
  6a6d65:	call   rbx
  6a6d67:	test   eax,eax
  6a6d69:	setne  al
  6a6d6c:	mov    BYTE PTR [rbp-0x11],al
  6a6d6f:	movzx  eax,BYTE PTR [rbp-0x11]
  6a6d73:	xor    eax,0x1
  6a6d76:	test   al,al
  6a6d78:	je     0x6a6dbd
  6a6d7a:	mov    eax,DWORD PTR [rbp-0x1c]
  6a6d7d:	cdqe
  6a6d7f:	mov    rdx,rax
  6a6d82:	shl    rdx,0x5
  6a6d86:	lea    rax,[rip+0xd0dbf3]        # 0x13b4980
  6a6d8d:	lea    rax,[rdx+rax*1]
  6a6d91:	lea    rbx,[rbp-0x160]
  6a6d98:	mov    ecx,DWORD PTR [rbp-0x3d4]
  6a6d9e:	mov    edx,DWORD PTR [rbp-0x18]
  6a6da1:	mov    r8,rbx
  6a6da4:	mov    rsi,rax
  6a6da7:	lea    rdi,[rip+0xd0d662]        # 0x13b4410
  6a6dae:	mov    eax,0x0
  6a6db3:	call   0x44ae68
  6a6db8:	jmp    0x6a6f6b
  6a6dbd:	mov    rax,QWORD PTR [rbp-0x30]
  6a6dc1:	mov    esi,0xffffffff
  6a6dc6:	mov    rdi,rax
  6a6dc9:	call   0x4b9d40
  6a6dce:	cmp    eax,0x1
  6a6dd1:	sete   al
  6a6dd4:	test   al,al
  6a6dd6:	je     0x6a6e22
  6a6dd8:	mov    rax,QWORD PTR [rbp-0x30]
  6a6ddc:	mov    rdi,rax
  6a6ddf:	call   0x6b1366
  6a6de4:	mov    edx,eax
  6a6de6:	mov    rax,QWORD PTR [rbp-0x30]
  6a6dea:	mov    esi,edx
  6a6dec:	mov    rdi,rax
  6a6def:	call   0x4b9e24
  6a6df4:	movsd  xmm1,QWORD PTR [rip+0xd19404]        # 0x13c0200
  6a6dfc:	ucomisd xmm0,xmm1
  6a6e00:	sete   al
  6a6e03:	setnp  dl
  6a6e06:	and    eax,edx
  6a6e08:	test   al,al
  6a6e0a:	je     0x6a6e22
  6a6e0c:	mov    edx,DWORD PTR [rbp-0x58]
  6a6e0f:	mov    rax,QWORD PTR [rbp-0x30]
  6a6e13:	mov    esi,edx
  6a6e15:	mov    rdi,rax
  6a6e18:	call   0xf6798e
  6a6e1d:	jmp    0x6a6f6b
  6a6e22:	mov    rax,QWORD PTR [rbp-0x30]
  6a6e26:	mov    esi,0xffffffff
  6a6e2b:	mov    rdi,rax
  6a6e2e:	call   0x4b9d40
  6a6e33:	cmp    eax,0x2
  6a6e36:	setne  al
  6a6e39:	test   al,al
  6a6e3b:	je     0x6a6ed6
  6a6e41:	mov    eax,DWORD PTR [rbp-0x1c]
  6a6e44:	cdqe
  6a6e46:	mov    rdx,rax
  6a6e49:	shl    rdx,0x5
  6a6e4d:	lea    rax,[rip+0xd0db2c]        # 0x13b4980
  6a6e54:	lea    rax,[rdx+rax*1]
  6a6e58:	mov    rdx,rax
  6a6e5b:	lea    rsi,[rbp-0x160]
  6a6e62:	mov    ebx,DWORD PTR [rbp-0x3d4]
  6a6e68:	mov    ecx,DWORD PTR [rbp-0x18]
  6a6e6b:	lea    rax,[rbp-0x3c0]
  6a6e72:	mov    r9,rsi
  6a6e75:	mov    r8d,ebx
  6a6e78:	lea    rsi,[rip+0xd0d5c9]        # 0x13b4448
  6a6e7f:	mov    rdi,rax
  6a6e82:	mov    eax,0x0
  6a6e87:	call   0x44bfb8
  6a6e8c:	mov    edx,DWORD PTR [rbp-0x58]
  6a6e8f:	mov    rax,QWORD PTR [rbp-0x30]
  6a6e93:	mov    esi,edx
  6a6e95:	mov    rdi,rax
  6a6e98:	call   0xf6798e
  6a6e9d:	lea    rax,[rbp-0x3c0]
  6a6ea4:	mov    rdi,rax
  6a6ea7:	mov    eax,0x0
  6a6eac:	call   0xf5ef64
  6a6eb1:	lea    rax,[rbp-0x3c0]
  6a6eb8:	mov    rdi,rax
  6a6ebb:	call   0x44bf68
  6a6ec0:	mov    edx,DWORD PTR [rbp-0x58]
  6a6ec3:	mov    rax,QWORD PTR [rbp-0x30]
  6a6ec7:	mov    esi,edx
  6a6ec9:	mov    rdi,rax
  6a6ecc:	call   0xf6798e
  6a6ed1:	jmp    0x6a7139
  6a6ed6:	mov    rax,QWORD PTR [rbp-0x30]
  6a6eda:	mov    rdi,rax
  6a6edd:	call   0x6b1366
  6a6ee2:	mov    edx,eax
  6a6ee4:	mov    rax,QWORD PTR [rbp-0x30]
  6a6ee8:	mov    esi,edx
  6a6eea:	mov    rdi,rax
  6a6eed:	call   0x4b9e60
  6a6ef2:	mov    rdx,rax
  6a6ef5:	lea    rax,[rbp-0x290]
  6a6efc:	mov    rsi,rdx
  6a6eff:	mov    rdi,rax
  6a6f02:	call   0x44b3e8
  6a6f07:	mov    edx,DWORD PTR [rbp-0x58]
  6a6f0a:	mov    rax,QWORD PTR [rbp-0x30]
  6a6f0e:	mov    esi,edx
  6a6f10:	mov    rdi,rax
  6a6f13:	call   0xf6798e
  6a6f18:	cmp    DWORD PTR [rbp-0x1c],0x2
  6a6f1c:	jg     0x6a6f41
  6a6f1e:	mov    ebx,DWORD PTR [rbp-0x1c]
  6a6f21:	mov    ecx,DWORD PTR [rbp-0x3d4]
  6a6f27:	lea    rdx,[rbp-0x290]
  6a6f2e:	mov    rax,QWORD PTR [rbp-0x3c8]
  6a6f35:	mov    esi,ebx
  6a6f37:	mov    rdi,rax
  6a6f3a:	call   0x6a7146
  6a6f3f:	jmp    0x6a6f62
  6a6f41:	mov    ebx,DWORD PTR [rbp-0x1c]
  6a6f44:	mov    ecx,DWORD PTR [rbp-0x3d4]
  6a6f4a:	lea    rdx,[rbp-0x290]
  6a6f51:	mov    rax,QWORD PTR [rbp-0x3c8]
  6a6f58:	mov    esi,ebx
  6a6f5a:	mov    rdi,rax
  6a6f5d:	call   0x6a7396
  6a6f62:	add    DWORD PTR [rbp-0x18],0x1
  6a6f66:	jmp    0x6a6cf2
  6a6f6b:	add    DWORD PTR [rbp-0x1c],0x1
  6a6f6f:	cmp    DWORD PTR [rbp-0x1c],0x5
  6a6f73:	setle  al
  6a6f76:	test   al,al
  6a6f78:	jne    0x6a6ceb
  6a6f7e:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6f84:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6f8b:	movsxd rdx,eax
  6a6f8e:	mov    rax,rdx
  6a6f91:	shl    rax,0x2
  6a6f95:	add    rax,rdx
  6a6f98:	add    rax,rax
  6a6f9b:	add    rax,rdx
  6a6f9e:	shl    rax,0x5
  6a6fa2:	lea    rax,[rcx+rax*1]
  6a6fa6:	add    rax,0x9c
  6a6fac:	mov    eax,DWORD PTR [rax+0x8]
  6a6faf:	test   eax,eax
  6a6fb1:	jle    0x6a7018
  6a6fb3:	mov    esi,DWORD PTR [rbp-0x3d4]
  6a6fb9:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a6fbf:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a6fc6:	movsxd rdx,eax
  6a6fc9:	mov    rax,rdx
  6a6fcc:	shl    rax,0x2
  6a6fd0:	add    rax,rdx
  6a6fd3:	add    rax,rax
  6a6fd6:	add    rax,rdx
  6a6fd9:	shl    rax,0x5
  6a6fdd:	lea    rax,[rcx+rax*1]
  6a6fe1:	add    rax,0x9c
  6a6fe7:	mov    eax,DWORD PTR [rax+0x8]
  6a6fea:	lea    ecx,[rax+0x20]
  6a6fed:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a6ff4:	movsxd rdx,esi
  6a6ff7:	mov    rax,rdx
  6a6ffa:	shl    rax,0x2
  6a6ffe:	add    rax,rdx
  6a7001:	add    rax,rax
  6a7004:	add    rax,rdx
  6a7007:	shl    rax,0x5
  6a700b:	lea    rax,[rbx+rax*1]
  6a700f:	add    rax,0x9c
  6a7015:	mov    DWORD PTR [rax+0x8],ecx
  6a7018:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a701e:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a7025:	movsxd rdx,eax
  6a7028:	mov    rax,rdx
  6a702b:	shl    rax,0x2
  6a702f:	add    rax,rdx
  6a7032:	add    rax,rax
  6a7035:	add    rax,rdx
  6a7038:	shl    rax,0x5
  6a703c:	lea    rax,[rcx+rax*1]
  6a7040:	add    rax,0xd8
  6a7046:	mov    eax,DWORD PTR [rax+0x8]
  6a7049:	test   eax,eax
  6a704b:	jle    0x6a70b2
  6a704d:	mov    esi,DWORD PTR [rbp-0x3d4]
  6a7053:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a7059:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a7060:	movsxd rdx,eax
  6a7063:	mov    rax,rdx
  6a7066:	shl    rax,0x2
  6a706a:	add    rax,rdx
  6a706d:	add    rax,rax
  6a7070:	add    rax,rdx
  6a7073:	shl    rax,0x5
  6a7077:	lea    rax,[rcx+rax*1]
  6a707b:	add    rax,0xd8
  6a7081:	mov    eax,DWORD PTR [rax+0x8]
  6a7084:	lea    ecx,[rax-0x6]
  6a7087:	mov    rbx,QWORD PTR [rbp-0x3c8]
  6a708e:	movsxd rdx,esi
  6a7091:	mov    rax,rdx
  6a7094:	shl    rax,0x2
  6a7098:	add    rax,rdx
  6a709b:	add    rax,rax
  6a709e:	add    rax,rdx
  6a70a1:	shl    rax,0x5
  6a70a5:	lea    rax,[rbx+rax*1]
  6a70a9:	add    rax,0xd8
  6a70af:	mov    DWORD PTR [rax+0x8],ecx
  6a70b2:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a70b8:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a70bf:	movsxd rdx,eax
  6a70c2:	mov    rax,rdx
  6a70c5:	shl    rax,0x2
  6a70c9:	add    rax,rdx
  6a70cc:	add    rax,rax
  6a70cf:	add    rax,rdx
  6a70d2:	shl    rax,0x5
  6a70d6:	lea    rax,[rcx+rax*1]
  6a70da:	add    rax,0xd8
  6a70e0:	mov    eax,DWORD PTR [rax+0x8]
  6a70e3:	test   eax,eax
  6a70e5:	jns    0x6a711c
  6a70e7:	mov    eax,DWORD PTR [rbp-0x3d4]
  6a70ed:	mov    rcx,QWORD PTR [rbp-0x3c8]
  6a70f4:	movsxd rdx,eax
  6a70f7:	mov    rax,rdx
  6a70fa:	shl    rax,0x2
  6a70fe:	add    rax,rdx
  6a7101:	add    rax,rax
  6a7104:	add    rax,rdx
  6a7107:	shl    rax,0x5
  6a710b:	lea    rax,[rcx+rax*1]
  6a710f:	add    rax,0xd8
  6a7115:	mov    DWORD PTR [rax+0x8],0x0
  6a711c:	mov    edx,DWORD PTR [rbp-0x3d4]
  6a7122:	mov    rax,QWORD PTR [rbp-0x3c8]
  6a7129:	mov    esi,edx
  6a712b:	mov    rdi,rax
  6a712e:	call   0x69dbec
  6a7133:	jmp    0x6a7139
  6a7135:	nop
  6a7136:	jmp    0x6a7139
  6a7138:	nop
  6a7139:	add    rsp,0x3e0
  6a7140:	pop    rbx
  6a7141:	pop    r12
  6a7143:	leave
  6a7144:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-6f648c.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000006f648c <.data+0x2f648c>:
  6f648c:	push   rbp
  6f648d:	mov    rbp,rsp
  6f6490:	sub    rsp,0x20
  6f6494:	mov    QWORD PTR [rbp-0x18],rdi
  6f6498:	mov    QWORD PTR [rbp-0x20],rsi
  6f649c:	cmp    QWORD PTR [rbp-0x20],0x0
  6f64a1:	je     0x6f64ae
  6f64a3:	mov    rax,QWORD PTR [rbp-0x20]
  6f64a7:	movzx  eax,BYTE PTR [rax]
  6f64aa:	test   al,al
  6f64ac:	jne    0x6f64b8
  6f64ae:	mov    eax,0x0
  6f64b3:	jmp    0x6f6549
  6f64b8:	mov    rax,QWORD PTR [rbp-0x20]
  6f64bc:	mov    rdi,rax
  6f64bf:	call   0xf5680b
  6f64c4:	mov    DWORD PTR [rbp-0xc],eax
  6f64c7:	mov    rax,QWORD PTR [rbp-0x18]
  6f64cb:	mov    rax,QWORD PTR [rax]
  6f64ce:	mov    edx,DWORD PTR [rbp-0xc]
  6f64d1:	mov    esi,edx
  6f64d3:	mov    rdi,rax
  6f64d6:	call   0xf68302
  6f64db:	mov    QWORD PTR [rbp-0x8],rax
  6f64df:	cmp    QWORD PTR [rbp-0x8],0x0
  6f64e4:	jne    0x6f6539
  6f64e6:	mov    rax,QWORD PTR [rbp-0x18]
  6f64ea:	mov    rax,QWORD PTR [rax]
  6f64ed:	mov    rdx,QWORD PTR [rbp-0x20]
  6f64f1:	mov    rsi,rdx
  6f64f4:	mov    rdi,rax
  6f64f7:	call   0xf68186
  6f64fc:	mov    QWORD PTR [rbp-0x8],rax
  6f6500:	cmp    QWORD PTR [rbp-0x8],0x0
  6f6505:	je     0x6f6522
  6f6507:	mov    rax,QWORD PTR [rbp-0x8]
  6f650b:	mov    rax,QWORD PTR [rax]
  6f650e:	add    rax,0x20
  6f6512:	mov    rax,QWORD PTR [rax]
  6f6515:	mov    rdx,QWORD PTR [rbp-0x8]
  6f6519:	mov    rdi,rdx
  6f651c:	call   rax
  6f651e:	test   eax,eax
  6f6520:	jne    0x6f6529
  6f6522:	mov    eax,0x1
  6f6527:	jmp    0x6f652e
  6f6529:	mov    eax,0x0
  6f652e:	test   al,al
  6f6530:	je     0x6f6539
  6f6532:	mov    eax,0x0
  6f6537:	jmp    0x6f6549
  6f6539:	mov    rax,QWORD PTR [rip+0x1797920]        # 0x1e8de60
  6f6540:	mov    edx,DWORD PTR [rbp-0xc]
  6f6543:	mov    DWORD PTR [rax],edx
  6f6545:	mov    rax,QWORD PTR [rbp-0x8]
  6f6549:	leave
  6f654a:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-76193c.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000076193c <.data+0x36193c>:
  76193c:	push   rbp
  76193d:	mov    rbp,rsp
  761940:	sub    rsp,0x20
  761944:	mov    QWORD PTR [rbp-0x18],rdi
  761948:	mov    QWORD PTR [rbp-0x20],rsi
  76194c:	mov    rax,QWORD PTR [rbp-0x18]
  761950:	add    rax,0x4ce0
  761956:	mov    esi,0x3b6
  76195b:	mov    rdi,rax
  76195e:	call   0xf60fc2
  761963:	mov    rax,QWORD PTR [rbp-0x18]
  761967:	add    rax,0x4ce0
  76196d:	mov    rdi,rax
  761970:	call   0xf61318
  761975:	mov    rax,QWORD PTR [rbp-0x18]
  761979:	sub    rax,0xffffffffffffff80
  76197d:	mov    edx,0xc
  761982:	mov    esi,0x5
  761987:	mov    rdi,rax
  76198a:	call   0x743c7c
  76198f:	mov    rax,QWORD PTR [rbp-0x18]
  761993:	add    rax,0x98
  761999:	mov    edx,0x46
  76199e:	mov    esi,0x5
  7619a3:	mov    rdi,rax
  7619a6:	call   0x743c7c
  7619ab:	mov    rax,QWORD PTR [rbp-0x18]
  7619af:	add    rax,0x50
  7619b3:	mov    edx,0x1
  7619b8:	mov    esi,0x1
  7619bd:	mov    rdi,rax
  7619c0:	call   0x743c7c
  7619c5:	mov    rax,QWORD PTR [rbp-0x18]
  7619c9:	add    rax,0x68
  7619cd:	mov    edx,0x24
  7619d2:	mov    esi,0x1
  7619d7:	mov    rdi,rax
  7619da:	call   0x743c7c
  7619df:	mov    rax,QWORD PTR [rbp-0x18]
  7619e3:	add    rax,0x158
  7619e9:	mov    edx,0x24
  7619ee:	mov    esi,0x1
  7619f3:	mov    rdi,rax
  7619f6:	call   0x743c7c
  7619fb:	mov    rax,QWORD PTR [rbp-0x18]
  7619ff:	add    rax,0xb0
  761a05:	mov    edx,0xa
  761a0a:	mov    esi,0xa
  761a0f:	mov    rdi,rax
  761a12:	call   0x743c7c
  761a17:	mov    rax,QWORD PTR [rbp-0x18]
  761a1b:	add    rax,0xf8
  761a21:	mov    edx,0x7
  761a26:	mov    esi,0x5
  761a2b:	mov    rdi,rax
  761a2e:	call   0x743c7c
  761a33:	mov    rax,QWORD PTR [rbp-0x18]
  761a37:	add    rax,0x110
  761a3d:	mov    edx,0x2
  761a42:	mov    esi,0x5
  761a47:	mov    rdi,rax
  761a4a:	call   0x743c7c
  761a4f:	mov    rax,QWORD PTR [rbp-0x18]
  761a53:	add    rax,0x170
  761a59:	mov    edx,0x1
  761a5e:	mov    esi,0x8
  761a63:	mov    rdi,rax
  761a66:	call   0x743c7c
  761a6b:	mov    rax,QWORD PTR [rbp-0x18]
  761a6f:	add    rax,0x188
  761a75:	mov    edx,0x2
  761a7a:	mov    esi,0x5
  761a7f:	mov    rdi,rax
  761a82:	call   0x743c7c
  761a87:	mov    rax,QWORD PTR [rbp-0x18]
  761a8b:	add    rax,0x1a0
  761a91:	mov    edx,0x1
  761a96:	mov    esi,0x10
  761a9b:	mov    rdi,rax
  761a9e:	call   0x743c7c
  761aa3:	mov    rax,QWORD PTR [rbp-0x18]
  761aa7:	add    rax,0x1b8
  761aad:	mov    edx,0x1
  761ab2:	mov    esi,0x1
  761ab7:	mov    rdi,rax
  761aba:	call   0x743c7c
  761abf:	mov    rax,QWORD PTR [rbp-0x18]
  761ac3:	add    rax,0x1d0
  761ac9:	mov    edx,0x1
  761ace:	mov    esi,0x1
  761ad3:	mov    rdi,rax
  761ad6:	call   0x743c7c
  761adb:	mov    rax,QWORD PTR [rbp-0x18]
  761adf:	add    rax,0x1e8
  761ae5:	mov    edx,0x2
  761aea:	mov    esi,0x5
  761aef:	mov    rdi,rax
  761af2:	call   0x743c7c
  761af7:	mov    rax,QWORD PTR [rbp-0x18]
  761afb:	add    rax,0x200
  761b01:	mov    edx,0x1
  761b06:	mov    esi,0x4
  761b0b:	mov    rdi,rax
  761b0e:	call   0x743c7c
  761b13:	mov    rax,QWORD PTR [rbp-0x18]
  761b17:	add    rax,0x230
  761b1d:	mov    edx,0x1
  761b22:	mov    esi,0x1
  761b27:	mov    rdi,rax
  761b2a:	call   0x743c7c
  761b2f:	mov    rax,QWORD PTR [rbp-0x18]
  761b33:	add    rax,0x248
  761b39:	mov    edx,0x2
  761b3e:	mov    esi,0x5
  761b43:	mov    rdi,rax
  761b46:	call   0x743c7c
  761b4b:	mov    rax,QWORD PTR [rbp-0x18]
  761b4f:	add    rax,0x260
  761b55:	mov    edx,0x2
  761b5a:	mov    esi,0x5
  761b5f:	mov    rdi,rax
  761b62:	call   0x743c7c
  761b67:	mov    rax,QWORD PTR [rbp-0x18]
  761b6b:	add    rax,0x278
  761b71:	mov    edx,0x1e
  761b76:	mov    esi,0x1
  761b7b:	mov    rdi,rax
  761b7e:	call   0x743c7c
  761b83:	mov    rax,QWORD PTR [rbp-0x18]
  761b87:	add    rax,0x290
  761b8d:	mov    edx,0x1e
  761b92:	mov    esi,0xa
  761b97:	mov    rdi,rax
  761b9a:	call   0x743c7c
  761b9f:	mov    rax,QWORD PTR [rbp-0x18]
  761ba3:	mov    DWORD PTR [rax+0x4c],0x0
  761baa:	mov    rax,QWORD PTR [rbp-0x18]
  761bae:	mov    DWORD PTR [rax+0x4cf4],0x0
  761bb8:	mov    rax,QWORD PTR [rbp-0x18]
  761bbc:	mov    DWORD PTR [rax+0x4cf8],0x0
  761bc6:	mov    rax,QWORD PTR [rbp-0x18]
  761bca:	mov    eax,DWORD PTR [rax+0x4cf4]
  761bd0:	mov    edx,eax
  761bd2:	or     edx,0x2
  761bd5:	mov    rax,QWORD PTR [rbp-0x18]
  761bd9:	mov    DWORD PTR [rax+0x4cf4],edx
  761bdf:	mov    rax,QWORD PTR [rbp-0x18]
  761be3:	mov    DWORD PTR [rax+0x4d3c],0x0
  761bed:	mov    rax,QWORD PTR [rbp-0x18]
  761bf1:	mov    DWORD PTR [rax+0x4d40],0x0
  761bfb:	mov    rax,QWORD PTR [rbp-0x18]
  761bff:	mov    rdi,rax
  761c02:	call   0x76da7c
  761c07:	mov    rax,QWORD PTR [rbp-0x18]
  761c0b:	mov    DWORD PTR [rax],0x2
  761c11:	mov    DWORD PTR [rbp-0x4],0x0
  761c18:	jmp    0x761c41
  761c1a:	mov    eax,DWORD PTR [rbp-0x4]
  761c1d:	movsxd rdx,eax
  761c20:	mov    rax,rdx
  761c23:	add    rax,rax
  761c26:	add    rax,rdx
  761c29:	shl    rax,0x3
  761c2d:	add    rax,0x50
  761c31:	add    rax,QWORD PTR [rbp-0x18]
  761c35:	mov    rdi,rax
  761c38:	call   0x743df2
  761c3d:	add    DWORD PTR [rbp-0x4],0x1
  761c41:	cmp    DWORD PTR [rbp-0x4],0x18
  761c45:	setle  al
  761c48:	test   al,al
  761c4a:	jne    0x761c1a
  761c4c:	mov    rax,QWORD PTR [rbp-0x18]
  761c50:	mov    rdx,QWORD PTR [rbp-0x20]
  761c54:	mov    QWORD PTR [rax+0x8],rdx
  761c58:	mov    rax,QWORD PTR [rbp-0x18]
  761c5c:	mov    DWORD PTR [rax+0x48],0x0
  761c63:	leave
  761c64:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-76278e.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000076278e <.data+0x36278e>:
  76278e:	push   rbp
  76278f:	mov    rbp,rsp
  762792:	push   r15
  762794:	push   r14
  762796:	push   r13
  762798:	push   r12
  76279a:	push   rbx
  76279b:	sub    rsp,0x78
  76279f:	mov    QWORD PTR [rbp-0x78],rdi
  7627a3:	mov    DWORD PTR [rbp-0x7c],esi
  7627a6:	mov    DWORD PTR [rbp-0x80],edx
  7627a9:	mov    DWORD PTR [rbp-0x84],ecx
  7627af:	mov    DWORD PTR [rbp-0x88],r8d
  7627b6:	mov    DWORD PTR [rbp-0x8c],r9d
  7627bd:	mov    DWORD PTR [rbp-0x58],0x0
  7627c4:	mov    DWORD PTR [rbp-0x54],0x0
  7627cb:	mov    rax,QWORD PTR [rip+0x172bcf6]        # 0x1e8e4c8
  7627d2:	mov    rax,QWORD PTR [rax+0x12a9f8]
  7627d9:	mov    edx,DWORD PTR [rbp-0x7c]
  7627dc:	mov    esi,edx
  7627de:	mov    rdi,rax
  7627e1:	call   0x4f3e80
  7627e6:	mov    QWORD PTR [rbp-0x50],rax
  7627ea:	mov    rax,QWORD PTR [rbp-0x50]
  7627ee:	mov    rax,QWORD PTR [rax+0x588]
  7627f5:	test   rax,rax
  7627f8:	jne    0x762a0d
  7627fe:	mov    rax,QWORD PTR [rbp-0x78]
  762802:	add    rax,0x4ce0
  762808:	mov    esi,0x1
  76280d:	mov    rdi,rax
  762810:	call   0xf61386
  762815:	mov    DWORD PTR [rbp-0x54],eax
  762818:	cmp    DWORD PTR [rbp-0x54],0x0
  76281c:	je     0x762a0e
  762822:	cmp    DWORD PTR [rbp-0x84],0xffffffff
  762829:	je     0x762834
  76282b:	cmp    DWORD PTR [rbp-0x88],0xffffffff
  762832:	jne    0x762896
  762834:	mov    eax,DWORD PTR [rbp-0x80]
  762837:	movsxd rdx,eax
  76283a:	mov    rax,rdx
  76283d:	add    rax,rax
  762840:	add    rax,rdx
  762843:	shl    rax,0x3
  762847:	add    rax,0x50
  76284b:	add    rax,QWORD PTR [rbp-0x78]
  76284f:	lea    rdx,[rbp-0x60]
  762853:	mov    rsi,rdx
  762856:	mov    rdi,rax
  762859:	call   0x7444f2
  76285e:	test   eax,eax
  762860:	setne  al
  762863:	test   al,al
  762865:	je     0x76287b
  762867:	mov    eax,DWORD PTR [rbp-0x60]
  76286a:	mov    DWORD PTR [rbp-0x84],eax
  762870:	mov    eax,DWORD PTR [rbp-0x5c]
  762873:	mov    DWORD PTR [rbp-0x88],eax
  762879:	jmp    0x762896
  76287b:	mov    DWORD PTR [rbp-0x84],0xffffffff
  762885:	mov    DWORD PTR [rbp-0x88],0xffffffff
  76288f:	mov    DWORD PTR [rbp-0x58],0xfffffffc
  762896:	cmp    DWORD PTR [rbp-0x84],0xffffffff
  76289d:	je     0x762a0e
  7628a3:	mov    eax,DWORD PTR [rbp-0x54]
  7628a6:	mov    rcx,QWORD PTR [rbp-0x78]
  7628aa:	movsxd rdx,eax
  7628ad:	mov    rax,rdx
  7628b0:	shl    rax,0x2
  7628b4:	add    rax,rdx
  7628b7:	shl    rax,0x2
  7628bb:	lea    rax,[rcx+rax*1]
  7628bf:	lea    rdx,[rax+0x2a0]
  7628c6:	mov    eax,DWORD PTR [rbp-0x7c]
  7628c9:	mov    DWORD PTR [rdx+0x8],eax
  7628cc:	mov    eax,DWORD PTR [rbp-0x54]
  7628cf:	mov    rcx,QWORD PTR [rbp-0x78]
  7628d3:	movsxd rdx,eax
  7628d6:	mov    rax,rdx
  7628d9:	shl    rax,0x2
  7628dd:	add    rax,rdx
  7628e0:	shl    rax,0x2
  7628e4:	lea    rax,[rcx+rax*1]
  7628e8:	lea    rdx,[rax+0x2a0]
  7628ef:	mov    eax,DWORD PTR [rbp-0x80]
  7628f2:	mov    DWORD PTR [rdx+0xc],eax
  7628f5:	mov    eax,DWORD PTR [rbp-0x54]
  7628f8:	mov    rcx,QWORD PTR [rbp-0x78]
  7628fc:	movsxd rdx,eax
  7628ff:	mov    rax,rdx
  762902:	shl    rax,0x2
  762906:	add    rax,rdx
  762909:	shl    rax,0x2
  76290d:	lea    rax,[rcx+rax*1]
  762911:	lea    rdx,[rax+0x2a0]
  762918:	mov    eax,DWORD PTR [rbp-0x84]
  76291e:	mov    DWORD PTR [rdx+0x10],eax
  762921:	mov    eax,DWORD PTR [rbp-0x54]
  762924:	mov    rcx,QWORD PTR [rbp-0x78]
  762928:	movsxd rdx,eax
  76292b:	mov    rax,rdx
  76292e:	shl    rax,0x2
  762932:	add    rax,rdx
  762935:	shl    rax,0x2
  762939:	lea    rax,[rcx+rax*1]
  76293d:	lea    rdx,[rax+0x2a0]
  762944:	mov    eax,DWORD PTR [rbp-0x88]
  76294a:	mov    DWORD PTR [rdx+0x14],eax
  76294d:	cmp    QWORD PTR [rbp-0x50],0x0
  762952:	je     0x762970
  762954:	mov    rax,QWORD PTR [rbp-0x50]
  762958:	mov    esi,0x1
  76295d:	mov    rdi,rax
  762960:	call   0x4b9f1c
  762965:	test   eax,eax
  762967:	je     0x762970
  762969:	mov    eax,0x1
  76296e:	jmp    0x762975
  762970:	mov    eax,0x0
  762975:	test   al,al
  762977:	je     0x762995
  762979:	mov    rax,QWORD PTR [rbp-0x78]
  76297d:	mov    rbx,QWORD PTR [rax+0x8]
  762981:	call   0xd3943c
  762986:	mov    rdx,QWORD PTR [rbp-0x50]
  76298a:	mov    rsi,rbx
  76298d:	mov    rdi,rax
  762990:	call   0xd3986a
  762995:	cmp    DWORD PTR [rbp-0x80],0x1
  762999:	jne    0x7629cf
  76299b:	mov    ecx,DWORD PTR [rbp-0x8c]
  7629a1:	mov    edx,DWORD PTR [rbp-0x88]
  7629a7:	mov    ebx,DWORD PTR [rbp-0x54]
  7629aa:	mov    rax,QWORD PTR [rbp-0x78]
  7629ae:	mov    esi,ebx
  7629b0:	mov    rdi,rax
  7629b3:	call   0x764c52
  7629b8:	mov    DWORD PTR [rbp-0x54],eax
  7629bb:	cmp    DWORD PTR [rbp-0x54],0x0
  7629bf:	setg   al
  7629c2:	test   al,al
  7629c4:	je     0x762a0e
  7629c6:	mov    DWORD PTR [rbp-0x58],0x1
  7629cd:	jmp    0x762a0e
  7629cf:	mov    edi,DWORD PTR [rbp-0x8c]
  7629d5:	mov    esi,DWORD PTR [rbp-0x88]
  7629db:	mov    ecx,DWORD PTR [rbp-0x84]
  7629e1:	mov    edx,DWORD PTR [rbp-0x80]
  7629e4:	mov    ebx,DWORD PTR [rbp-0x54]
  7629e7:	mov    rax,QWORD PTR [rbp-0x78]
  7629eb:	mov    r9d,edi
  7629ee:	mov    r8d,esi
  7629f1:	mov    esi,ebx
  7629f3:	mov    rdi,rax
  7629f6:	call   0x770350
  7629fb:	test   eax,eax
  7629fd:	setg   al
  762a00:	test   al,al
  762a02:	je     0x762a0e
  762a04:	mov    DWORD PTR [rbp-0x58],0x1
  762a0b:	jmp    0x762a0e
  762a0d:	nop
  762a0e:	cmp    DWORD PTR [rbp-0x58],0x0
  762a12:	jle    0x762cc2
  762a18:	mov    ecx,DWORD PTR [rbp-0x8c]
  762a1e:	mov    edx,DWORD PTR [rbp-0x80]
  762a21:	mov    rbx,QWORD PTR [rbp-0x50]
  762a25:	mov    rax,QWORD PTR [rbp-0x78]
  762a29:	mov    rsi,rbx
  762a2c:	mov    rdi,rax
  762a2f:	call   0x761dc4
  762a34:	mov    rax,QWORD PTR [rbp-0x50]
  762a38:	mov    rax,QWORD PTR [rax+0x588]
  762a3f:	test   rax,rax
  762a42:	je     0x762b70
  762a48:	mov    rax,QWORD PTR [rbp-0x50]
  762a4c:	mov    rax,QWORD PTR [rax+0x588]
  762a53:	mov    edx,DWORD PTR [rax+0x178]
  762a59:	mov    rax,QWORD PTR [rip+0x172ba68]        # 0x1e8e4c8
  762a60:	mov    rax,QWORD PTR [rax+0x12a9e8]
  762a67:	mov    esi,edx
  762a69:	mov    rdi,rax
  762a6c:	call   0x4bb42e
  762a71:	mov    QWORD PTR [rbp-0x48],rax
  762a75:	mov    rax,QWORD PTR [rbp-0x78]
  762a79:	mov    rax,QWORD PTR [rax+0x8]
  762a7d:	mov    edx,DWORD PTR [rax+0x178]
  762a83:	mov    rax,QWORD PTR [rip+0x172ba3e]        # 0x1e8e4c8
  762a8a:	mov    rax,QWORD PTR [rax+0x12a9e8]
  762a91:	mov    esi,edx
  762a93:	mov    rdi,rax
  762a96:	call   0x4bb42e
  762a9b:	mov    QWORD PTR [rbp-0x40],rax
  762a9f:	cmp    QWORD PTR [rbp-0x40],0x0
  762aa4:	je     0x762b70
  762aaa:	mov    rax,QWORD PTR [rbp-0x40]
  762aae:	lea    rdx,[rbp-0x68]
  762ab2:	lea    rcx,[rbp-0x64]
  762ab6:	mov    rsi,rcx
  762ab9:	mov    rdi,rax
  762abc:	call   0x5ffc8a
  762ac1:	cmp    QWORD PTR [rbp-0x48],0x0
  762ac6:	je     0x762b25
  762ac8:	mov    rax,QWORD PTR [rbp-0x48]
  762acc:	lea    r15,[rax+0xac]
  762ad3:	mov    ebx,DWORD PTR [rbp-0x68]
  762ad6:	mov    r14d,DWORD PTR [rbp-0x64]
  762ada:	mov    rax,QWORD PTR [rbp-0x40]
  762ade:	mov    r13d,DWORD PTR [rax+0x70]
  762ae2:	mov    rax,QWORD PTR [rbp-0x40]
  762ae6:	lea    r12,[rax+0xac]
  762aed:	mov    rax,QWORD PTR [rbp-0x50]
  762af1:	mov    rdi,rax
  762af4:	call   0x74d0b6
  762af9:	mov    QWORD PTR [rsp+0x8],r15
  762afe:	mov    DWORD PTR [rsp],ebx
  762b01:	mov    r9d,r14d
  762b04:	mov    r8d,r13d
  762b07:	mov    rcx,r12
  762b0a:	mov    rdx,rax
  762b0d:	lea    rsi,[rip+0xc889fc]        # 0x13eb510
  762b14:	mov    edi,0x4
  762b19:	mov    eax,0x0
  762b1e:	call   0xf6029c
  762b23:	jmp    0x762b70
  762b25:	mov    ebx,DWORD PTR [rbp-0x68]
  762b28:	mov    r14d,DWORD PTR [rbp-0x64]
  762b2c:	mov    rax,QWORD PTR [rbp-0x40]
  762b30:	mov    r13d,DWORD PTR [rax+0x70]
  762b34:	mov    rax,QWORD PTR [rbp-0x40]
  762b38:	lea    r12,[rax+0xac]
  762b3f:	mov    rax,QWORD PTR [rbp-0x50]
  762b43:	mov    rdi,rax
  762b46:	call   0x74d0b6
  762b4b:	mov    DWORD PTR [rsp],ebx
  762b4e:	mov    r9d,r14d
  762b51:	mov    r8d,r13d
  762b54:	mov    rcx,r12
  762b57:	mov    rdx,rax
  762b5a:	lea    rsi,[rip+0xc88a0f]        # 0x13eb570
  762b61:	mov    edi,0x4
  762b66:	mov    eax,0x0
  762b6b:	call   0xf6029c
  762b70:	mov    rax,QWORD PTR [rbp-0x78]
  762b74:	mov    rdx,QWORD PTR [rax+0x8]
  762b78:	mov    rax,QWORD PTR [rbp-0x50]
  762b7c:	mov    QWORD PTR [rax+0x588],rdx
  762b83:	mov    rax,QWORD PTR [rbp-0x78]
  762b87:	mov    rdx,QWORD PTR [rax+0x8]
  762b8b:	mov    rax,QWORD PTR [rbp-0x50]
  762b8f:	mov    QWORD PTR [rax+0x590],rdx
  762b96:	mov    rax,QWORD PTR [rbp-0x50]
  762b9a:	mov    esi,0x100
  762b9f:	mov    rdi,rax
  762ba2:	call   0x4b9f1c
  762ba7:	test   eax,eax
  762ba9:	setne  al
  762bac:	test   al,al
  762bae:	je     0x762bde
  762bb0:	mov    rax,QWORD PTR [rbp-0x50]
  762bb4:	mov    ebx,DWORD PTR [rax+0x550]
  762bba:	mov    rax,QWORD PTR [rbp-0x78]
  762bbe:	mov    rcx,QWORD PTR [rax+0x8]
  762bc2:	mov    edx,DWORD PTR [rbp-0x54]
  762bc5:	mov    rax,QWORD PTR [rbp-0x50]
  762bc9:	mov    r8d,ebx
  762bcc:	mov    rsi,rax
  762bcf:	mov    rax,QWORD PTR [rip+0x1729e12]        # 0x1e8c9e8
  762bd6:	mov    rdi,rax
  762bd9:	call   0xa50508
  762bde:	mov    rax,QWORD PTR [rbp-0x78]
  762be2:	mov    rsi,QWORD PTR [rax+0x8]
  762be6:	mov    ebx,DWORD PTR [rbp-0x88]
  762bec:	mov    ecx,DWORD PTR [rbp-0x84]
  762bf2:	mov    edx,DWORD PTR [rbp-0x80]
  762bf5:	mov    eax,DWORD PTR [rbp-0x7c]
  762bf8:	mov    DWORD PTR [rsp+0x8],0x0
  762c00:	mov    DWORD PTR [rsp],0x1
  762c07:	mov    r9,rsi
  762c0a:	mov    r8d,ebx
  762c0d:	mov    esi,eax
  762c0f:	mov    rax,QWORD PTR [rip+0x1729dd2]        # 0x1e8c9e8
  762c16:	lea    rdi,[rax+0x2950]
  762c1d:	call   0x64b422
  762c22:	mov    rax,QWORD PTR [rbp-0x50]
  762c26:	mov    rdi,rax
  762c29:	call   0x74cf50
  762c2e:	test   eax,eax
  762c30:	jne    0x762c76
  762c32:	mov    rax,QWORD PTR [rbp-0x50]
  762c36:	mov    rdi,rax
  762c39:	call   0x74cf86
  762c3e:	test   eax,eax
  762c40:	js     0x762c76
  762c42:	mov    rax,QWORD PTR [rbp-0x50]
  762c46:	mov    rdi,rax
  762c49:	call   0x74cf86
  762c4e:	cmp    eax,0xe
  762c51:	jg     0x762c76
  762c53:	mov    rax,QWORD PTR [rbp-0x50]
  762c57:	mov    eax,DWORD PTR [rax+0xa4]
  762c5d:	test   eax,eax
  762c5f:	jle    0x762c76
  762c61:	mov    rax,QWORD PTR [rbp-0x50]
  762c65:	mov    esi,0x20000
  762c6a:	mov    rdi,rax
  762c6d:	call   0x4b9f1c
  762c72:	test   eax,eax
  762c74:	je     0x762c8b
  762c76:	mov    rax,QWORD PTR [rbp-0x50]
  762c7a:	mov    esi,0x10000
  762c7f:	mov    rdi,rax
  762c82:	call   0x4b9f1c
  762c87:	test   eax,eax
  762c89:	je     0x762c92
  762c8b:	mov    eax,0x1
  762c90:	jmp    0x762c97
  762c92:	mov    eax,0x0
  762c97:	test   al,al
  762c99:	je     0x762d4c
  762c9f:	mov    rax,QWORD PTR [rbp-0x78]
  762ca3:	mov    rax,QWORD PTR [rax+0x8]
  762ca7:	lea    rdx,[rax+0x91060]
  762cae:	mov    rax,QWORD PTR [rbp-0x50]
  762cb2:	mov    rsi,rax
  762cb5:	mov    rdi,rdx
  762cb8:	call   0xab72a8
  762cbd:	jmp    0x762d4c
  762cc2:	cmp    DWORD PTR [rbp-0x54],0x0
  762cc6:	jle    0x762ce0
  762cc8:	mov    rax,QWORD PTR [rbp-0x78]
  762ccc:	lea    rdx,[rax+0x4ce0]
  762cd3:	mov    eax,DWORD PTR [rbp-0x54]
  762cd6:	mov    esi,eax
  762cd8:	mov    rdi,rdx
  762cdb:	call   0xf6108e
  762ce0:	mov    eax,DWORD PTR [rbp-0x58]
  762ce3:	mov    DWORD PTR [rbp-0x54],eax
  762ce6:	mov    rax,QWORD PTR [rbp-0x78]
  762cea:	mov    rax,QWORD PTR [rax+0x8]
  762cee:	mov    rdi,rax
  762cf1:	call   0x4e3452
  762cf6:	mov    QWORD PTR [rbp-0x38],rax
  762cfa:	cmp    QWORD PTR [rbp-0x38],0x0
  762cff:	je     0x762d4c
  762d01:	mov    rax,QWORD PTR [rbp-0x38]
  762d05:	lea    rbx,[rax+0xac]
  762d0c:	mov    esi,DWORD PTR [rbp-0x84]
  762d12:	mov    ecx,DWORD PTR [rbp-0x80]
  762d15:	mov    eax,DWORD PTR [rbp-0x7c]
  762d18:	mov    edx,DWORD PTR [rbp-0x8c]
  762d1e:	mov    DWORD PTR [rsp+0x8],edx
  762d22:	mov    edx,DWORD PTR [rbp-0x88]
  762d28:	mov    DWORD PTR [rsp],edx
  762d2b:	mov    r9d,esi
  762d2e:	mov    r8d,ecx
  762d31:	mov    ecx,eax
  762d33:	mov    rdx,rbx
  762d36:	lea    rsi,[rip+0xc88883]        # 0x13eb5c0
  762d3d:	mov    edi,0x3
  762d42:	mov    eax,0x0
  762d47:	call   0xf6029c
  762d4c:	mov    eax,DWORD PTR [rbp-0x54]
  762d4f:	add    rsp,0x78
  762d53:	pop    rbx
  762d54:	pop    r12
  762d56:	pop    r13
  762d58:	pop    r14
  762d5a:	pop    r15
  762d5c:	leave
  762d5d:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-76997c.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000076997c <.data+0x36997c>:
  76997c:	push   rbp
  76997d:	mov    rbp,rsp
  769980:	sub    rsp,0x20
  769984:	mov    QWORD PTR [rbp-0x18],rdi
  769988:	mov    DWORD PTR [rbp-0x1c],esi
  76998b:	mov    rax,QWORD PTR [rbp-0x18]
  76998f:	lea    rcx,[rax+0x68]
  769993:	mov    eax,DWORD PTR [rbp-0x1c]
  769996:	mov    edx,eax
  769998:	mov    esi,0x0
  76999d:	mov    rdi,rcx
  7699a0:	call   0x74401a
  7699a5:	mov    DWORD PTR [rbp-0x4],eax
  7699a8:	cmp    DWORD PTR [rbp-0x4],0x0
  7699ac:	jle    0x7699fe
  7699ae:	mov    eax,DWORD PTR [rbp-0x4]
  7699b1:	mov    rcx,QWORD PTR [rbp-0x18]
  7699b5:	movsxd rdx,eax
  7699b8:	mov    rax,rdx
  7699bb:	shl    rax,0x2
  7699bf:	add    rax,rdx
  7699c2:	shl    rax,0x2
  7699c6:	lea    rax,[rcx+rax*1]
  7699ca:	add    rax,0x2a0
  7699d0:	mov    eax,DWORD PTR [rax+0x8]
  7699d3:	test   eax,eax
  7699d5:	jle    0x7699fe
  7699d7:	mov    eax,DWORD PTR [rbp-0x4]
  7699da:	mov    rcx,QWORD PTR [rbp-0x18]
  7699de:	movsxd rdx,eax
  7699e1:	mov    rax,rdx
  7699e4:	shl    rax,0x2
  7699e8:	add    rax,rdx
  7699eb:	shl    rax,0x2
  7699ef:	lea    rax,[rcx+rax*1]
  7699f3:	add    rax,0x2a0
  7699f9:	mov    eax,DWORD PTR [rax+0x8]
  7699fc:	jmp    0x769a03
  7699fe:	mov    eax,0x0
  769a03:	leave
  769a04:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-78a040.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000078a040 <.data+0x38a040>:
  78a040:	push   rbp
  78a041:	mov    rbp,rsp
  78a044:	sub    rsp,0x10
  78a048:	mov    QWORD PTR [rbp-0x8],rdi
  78a04c:	mov    rax,QWORD PTR [rbp-0x8]
  78a050:	lea    rsi,[rip+0xc64e0b]        # 0x13eee62
  78a057:	mov    rdi,rax
  78a05a:	call   0x78a288
  78a05f:	mov    rax,QWORD PTR [rbp-0x8]
  78a063:	lea    rsi,[rip+0xc64e10]        # 0x13eee7a
  78a06a:	mov    rdi,rax
  78a06d:	call   0x78a288
  78a072:	mov    rax,QWORD PTR [rbp-0x8]
  78a076:	lea    rsi,[rip+0xc64e16]        # 0x13eee93
  78a07d:	mov    rdi,rax
  78a080:	call   0x78a288
  78a085:	mov    rax,QWORD PTR [rbp-0x8]
  78a089:	lea    rsi,[rip+0xc64e1a]        # 0x13eeeaa
  78a090:	mov    rdi,rax
  78a093:	call   0x78a288
  78a098:	mov    rax,QWORD PTR [rbp-0x8]
  78a09c:	lea    rsi,[rip+0xc64e21]        # 0x13eeec4
  78a0a3:	mov    rdi,rax
  78a0a6:	call   0x78a288
  78a0ab:	mov    rax,QWORD PTR [rbp-0x8]
  78a0af:	lea    rsi,[rip+0xc64e26]        # 0x13eeedc
  78a0b6:	mov    rdi,rax
  78a0b9:	call   0x78a288
  78a0be:	mov    rax,QWORD PTR [rbp-0x8]
  78a0c2:	lea    rsi,[rip+0xc64e2c]        # 0x13eeef5
  78a0c9:	mov    rdi,rax
  78a0cc:	call   0x78a288
  78a0d1:	mov    rax,QWORD PTR [rbp-0x8]
  78a0d5:	lea    rsi,[rip+0xc64e33]        # 0x13eef0f
  78a0dc:	mov    rdi,rax
  78a0df:	call   0x78a288
  78a0e4:	mov    rax,QWORD PTR [rbp-0x8]
  78a0e8:	lea    rsi,[rip+0xc64e39]        # 0x13eef28
  78a0ef:	mov    rdi,rax
  78a0f2:	call   0x78a288
  78a0f7:	mov    rax,QWORD PTR [rbp-0x8]
  78a0fb:	lea    rsi,[rip+0xc64e3f]        # 0x13eef41
  78a102:	mov    rdi,rax
  78a105:	call   0x78a288
  78a10a:	mov    rax,QWORD PTR [rbp-0x8]
  78a10e:	lea    rsi,[rip+0xc64e44]        # 0x13eef59
  78a115:	mov    rdi,rax
  78a118:	call   0x78a288
  78a11d:	mov    rax,QWORD PTR [rbp-0x8]
  78a121:	lea    rsi,[rip+0xc64e47]        # 0x13eef6f
  78a128:	mov    rdi,rax
  78a12b:	call   0x78a288
  78a130:	mov    rax,QWORD PTR [rbp-0x8]
  78a134:	lea    rsi,[rip+0xc64e4d]        # 0x13eef88
  78a13b:	mov    rdi,rax
  78a13e:	call   0x78a288
  78a143:	mov    rax,QWORD PTR [rbp-0x8]
  78a147:	lea    rsi,[rip+0xc64e51]        # 0x13eef9f
  78a14e:	mov    rdi,rax
  78a151:	call   0x78a288
  78a156:	mov    rax,QWORD PTR [rbp-0x8]
  78a15a:	lea    rsi,[rip+0xc64e5b]        # 0x13eefbc
  78a161:	mov    rdi,rax
  78a164:	call   0x78a288
  78a169:	mov    rax,QWORD PTR [rbp-0x8]
  78a16d:	lea    rsi,[rip+0xc64e65]        # 0x13eefd9
  78a174:	mov    rdi,rax
  78a177:	call   0x78a288
  78a17c:	mov    rax,QWORD PTR [rbp-0x8]
  78a180:	lea    rsi,[rip+0xc64e6e]        # 0x13eeff5
  78a187:	mov    rdi,rax
  78a18a:	call   0x78a288
  78a18f:	mov    rax,QWORD PTR [rbp-0x8]
  78a193:	lea    rsi,[rip+0xc64e74]        # 0x13ef00e
  78a19a:	mov    rdi,rax
  78a19d:	call   0x78a288
  78a1a2:	mov    rax,QWORD PTR [rbp-0x8]
  78a1a6:	lea    rsi,[rip+0xc64e78]        # 0x13ef025
  78a1ad:	mov    rdi,rax
  78a1b0:	call   0x78a288
  78a1b5:	mov    rax,QWORD PTR [rbp-0x8]
  78a1b9:	lea    rsi,[rip+0xc64e7d]        # 0x13ef03d
  78a1c0:	mov    rdi,rax
  78a1c3:	call   0x78a288
  78a1c8:	mov    rax,QWORD PTR [rbp-0x8]
  78a1cc:	lea    rsi,[rip+0xc64e82]        # 0x13ef055
  78a1d3:	mov    rdi,rax
  78a1d6:	call   0x78a288
  78a1db:	mov    rax,QWORD PTR [rbp-0x8]
  78a1df:	lea    rsi,[rip+0xc64e88]        # 0x13ef06e
  78a1e6:	mov    rdi,rax
  78a1e9:	call   0x78a288
  78a1ee:	mov    rax,QWORD PTR [rbp-0x8]
  78a1f2:	lea    rsi,[rip+0xc64e8c]        # 0x13ef085
  78a1f9:	mov    rdi,rax
  78a1fc:	call   0x78c11e
  78a201:	mov    rax,QWORD PTR [rbp-0x8]
  78a205:	lea    rsi,[rip+0xc64e94]        # 0x13ef0a0
  78a20c:	mov    rdi,rax
  78a20f:	call   0x78a288
  78a214:	mov    rax,QWORD PTR [rbp-0x8]
  78a218:	lea    rsi,[rip+0xc64ea1]        # 0x13ef0c0
  78a21f:	mov    rdi,rax
  78a222:	call   0x78a288
  78a227:	mov    rax,QWORD PTR [rbp-0x8]
  78a22b:	lea    rsi,[rip+0xc64ead]        # 0x13ef0df
  78a232:	mov    rdi,rax
  78a235:	call   0x78a288
  78a23a:	mov    rax,QWORD PTR [rbp-0x8]
  78a23e:	lea    rsi,[rip+0xc64eb6]        # 0x13ef0fb
  78a245:	mov    rdi,rax
  78a248:	call   0x78a288
  78a24d:	mov    rax,QWORD PTR [rbp-0x8]
  78a251:	lea    rsi,[rip+0xc64ebd]        # 0x13ef115
  78a258:	mov    rdi,rax
  78a25b:	call   0x78a288
  78a260:	mov    rax,QWORD PTR [rbp-0x8]
  78a264:	lea    rsi,[rip+0xc64ecd]        # 0x13ef138
  78a26b:	mov    rdi,rax
  78a26e:	call   0x78a288
  78a273:	mov    rax,QWORD PTR [rbp-0x8]
  78a277:	lea    rsi,[rip+0xc64edb]        # 0x13ef159
  78a27e:	mov    rdi,rax
  78a281:	call   0x78a288
  78a286:	leave
  78a287:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-78a288.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

000000000078a288 <.data+0x38a288>:
  78a288:	push   rbp
  78a289:	mov    rbp,rsp
  78a28c:	push   r12
  78a28e:	push   rbx
  78a28f:	sub    rsp,0x420
  78a296:	mov    QWORD PTR [rbp-0x418],rdi
  78a29d:	mov    QWORD PTR [rbp-0x420],rsi
  78a2a4:	lea    rax,[rbp-0x2b0]
  78a2ab:	mov    rdi,rax
  78a2ae:	call   0x4baafe
  78a2b3:	mov    rax,QWORD PTR [rbp-0x420]
  78a2ba:	mov    edx,0x0
  78a2bf:	mov    esi,0x0
  78a2c4:	mov    rdi,rax
  78a2c7:	call   0xf5a0d4
  78a2cc:	mov    rdx,rax
  78a2cf:	lea    rax,[rbp-0x2b0]
  78a2d6:	mov    rsi,rdx
  78a2d9:	mov    rdi,rax
  78a2dc:	call   0x4baace
  78a2e1:	lea    rax,[rbp-0x2b0]
  78a2e8:	mov    rdi,rax
  78a2eb:	call   0x4bab2e
  78a2f0:	test   al,al
  78a2f2:	je     0x78c102
  78a2f8:	lea    rax,[rbp-0x2b0]
  78a2ff:	mov    rdi,rax
  78a302:	call   0x4bab46
  78a307:	mov    rdx,QWORD PTR [rax]
  78a30a:	add    rdx,0x28
  78a30e:	mov    rdx,QWORD PTR [rdx]
  78a311:	mov    rdi,rax
  78a314:	call   rdx
  78a316:	mov    DWORD PTR [rbp-0x2c],eax
  78a319:	mov    DWORD PTR [rbp-0x30],0x1
  78a320:	jmp    0x78c0cd
  78a325:	lea    rax,[rbp-0x410]
  78a32c:	mov    edx,0x114
  78a331:	mov    esi,0x0
  78a336:	mov    rdi,rax
  78a339:	call   0x44b268
  78a33e:	lea    rax,[rbp-0x2b0]
  78a345:	mov    rdi,rax
  78a348:	call   0x4bab46
  78a34d:	mov    rdx,QWORD PTR [rax]
  78a350:	add    rdx,0x38
  78a354:	mov    rbx,QWORD PTR [rdx]
  78a357:	mov    edx,DWORD PTR [rbp-0x30]
  78a35a:	lea    esi,[rdx+0x1]
  78a35d:	lea    rdx,[rbp-0x410]
  78a364:	mov    r9d,0x20
  78a36a:	mov    r8,rdx
  78a36d:	lea    rcx,[rip+0xc64e03]        # 0x13ef177
  78a374:	mov    edx,0x1
  78a379:	mov    rdi,rax
  78a37c:	call   rbx
  78a37e:	mov    DWORD PTR [rbp-0x28],eax
  78a381:	cmp    DWORD PTR [rbp-0x28],0x0
  78a385:	js     0x78c0bf
  78a38b:	lea    rax,[rbp-0x2b0]
  78a392:	mov    rdi,rax
  78a395:	call   0x4bab46
  78a39a:	mov    rdx,QWORD PTR [rax]
  78a39d:	add    rdx,0x50
  78a3a1:	mov    rbx,QWORD PTR [rdx]
  78a3a4:	mov    edx,DWORD PTR [rbp-0x30]
  78a3a7:	lea    esi,[rdx+0x1]
  78a3aa:	lea    rdx,[rbp-0x2c4]
  78a3b1:	mov    r8,rdx
  78a3b4:	mov    ecx,0x0
  78a3b9:	mov    edx,0x2
  78a3be:	mov    rdi,rax
  78a3c1:	call   rbx
  78a3c3:	mov    DWORD PTR [rbp-0x28],eax
  78a3c6:	cmp    DWORD PTR [rbp-0x28],0x0
  78a3ca:	js     0x78c0c2
  78a3d0:	mov    eax,DWORD PTR [rbp-0x2c4]
  78a3d6:	mov    BYTE PTR [rbp-0x2c0],al
  78a3dc:	lea    rax,[rbp-0x2b0]
  78a3e3:	mov    rdi,rax
  78a3e6:	call   0x4bab46
  78a3eb:	mov    rdx,QWORD PTR [rax]
  78a3ee:	add    rdx,0x50
  78a3f2:	mov    rbx,QWORD PTR [rdx]
  78a3f5:	mov    edx,DWORD PTR [rbp-0x30]
  78a3f8:	lea    esi,[rdx+0x1]
  78a3fb:	lea    rdx,[rbp-0x2c4]
  78a402:	mov    r8,rdx
  78a405:	mov    ecx,0x0
  78a40a:	mov    edx,0x3
  78a40f:	mov    rdi,rax
  78a412:	call   rbx
  78a414:	mov    DWORD PTR [rbp-0x28],eax
  78a417:	cmp    DWORD PTR [rbp-0x28],0x0
  78a41b:	js     0x78c0c5
  78a421:	mov    eax,DWORD PTR [rbp-0x2c4]
  78a427:	mov    BYTE PTR [rbp-0x2bf],al
  78a42d:	lea    rax,[rbp-0x2b0]
  78a434:	mov    rdi,rax
  78a437:	call   0x4bab46
  78a43c:	mov    rdx,QWORD PTR [rax]
  78a43f:	add    rdx,0x50
  78a443:	mov    rbx,QWORD PTR [rdx]
  78a446:	mov    edx,DWORD PTR [rbp-0x30]
  78a449:	lea    esi,[rdx+0x1]
  78a44c:	lea    rdx,[rbp-0x2c4]
  78a453:	mov    r8,rdx
  78a456:	mov    ecx,0x0
  78a45b:	mov    edx,0x4
  78a460:	mov    rdi,rax
  78a463:	call   rbx
  78a465:	mov    DWORD PTR [rbp-0x28],eax
  78a468:	cmp    DWORD PTR [rbp-0x28],0x0
  78a46c:	js     0x78c0c8
  78a472:	mov    eax,DWORD PTR [rbp-0x2c4]
  78a478:	mov    WORD PTR [rbp-0x2be],ax
  78a47f:	lea    rax,[rbp-0x2b0]
  78a486:	mov    rdi,rax
  78a489:	call   0x4bab46
  78a48e:	mov    rdx,QWORD PTR [rax]
  78a491:	add    rdx,0x50
  78a495:	mov    rbx,QWORD PTR [rdx]
  78a498:	mov    edx,DWORD PTR [rbp-0x30]
  78a49b:	lea    esi,[rdx+0x1]
  78a49e:	lea    rdx,[rbp-0x410]
  78a4a5:	add    rdx,0xac
  78a4ac:	mov    r8,rdx
  78a4af:	mov    ecx,0x0
  78a4b4:	mov    edx,0x5
  78a4b9:	mov    rdi,rax
  78a4bc:	call   rbx
  78a4be:	lea    rax,[rbp-0x2b0]
  78a4c5:	mov    rdi,rax
  78a4c8:	call   0x4bab46
  78a4cd:	mov    rdx,QWORD PTR [rax]
  78a4d0:	add    rdx,0x50
  78a4d4:	mov    rbx,QWORD PTR [rdx]
  78a4d7:	mov    edx,DWORD PTR [rbp-0x30]
  78a4da:	lea    esi,[rdx+0x1]
  78a4dd:	lea    rdx,[rbp-0x410]
  78a4e4:	add    rdx,0xa8
  78a4eb:	mov    r8,rdx
  78a4ee:	mov    ecx,0x0
  78a4f3:	mov    edx,0x6
  78a4f8:	mov    rdi,rax
  78a4fb:	call   rbx
  78a4fd:	lea    rax,[rbp-0x2b0]
  78a504:	mov    rdi,rax
  78a507:	call   0x4bab46
  78a50c:	mov    rdx,QWORD PTR [rax]
  78a50f:	add    rdx,0x50
  78a513:	mov    rbx,QWORD PTR [rdx]
  78a516:	mov    edx,DWORD PTR [rbp-0x30]
  78a519:	lea    esi,[rdx+0x1]
  78a51c:	lea    rdx,[rbp-0x410]
  78a523:	add    rdx,0xb0
  78a52a:	mov    r8,rdx
  78a52d:	mov    ecx,0x0
  78a532:	mov    edx,0x7
  78a537:	mov    rdi,rax
  78a53a:	call   rbx
  78a53c:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78a543:	cmp    al,0x2
  78a545:	jne    0x78a591
  78a547:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78a54e:	cmp    al,0x6
  78a550:	jne    0x78a591
  78a552:	lea    rax,[rbp-0x2b0]
  78a559:	mov    rdi,rax
  78a55c:	call   0x4bab46
  78a561:	mov    rdx,QWORD PTR [rax]
  78a564:	add    rdx,0x50
  78a568:	mov    rbx,QWORD PTR [rdx]
  78a56b:	mov    edx,DWORD PTR [rbp-0x30]
  78a56e:	lea    esi,[rdx+0x1]
  78a571:	lea    rdx,[rbp-0x410]
  78a578:	add    rdx,0x10c
  78a57f:	mov    r8,rdx
  78a582:	mov    ecx,0x0
  78a587:	mov    edx,0xa
  78a58c:	mov    rdi,rax
  78a58f:	call   rbx
  78a591:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78a598:	test   al,al
  78a59a:	jne    0x78aa6c
  78a5a0:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78a5a7:	cmp    al,0x6b
  78a5a9:	je     0x78a5ba
  78a5ab:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78a5b2:	cmp    al,0x70
  78a5b4:	jne    0x78aa6c
  78a5ba:	lea    rax,[rbp-0x2b0]
  78a5c1:	mov    rdi,rax
  78a5c4:	call   0x4bab46
  78a5c9:	mov    rdx,QWORD PTR [rax]
  78a5cc:	add    rdx,0x38
  78a5d0:	mov    rbx,QWORD PTR [rdx]
  78a5d3:	mov    edx,DWORD PTR [rbp-0x30]
  78a5d6:	lea    esi,[rdx+0x1]
  78a5d9:	lea    rdx,[rbp-0x2f0]
  78a5e0:	mov    r9d,0x20
  78a5e6:	mov    r8,rdx
  78a5e9:	lea    rcx,[rip+0xc64b87]        # 0x13ef177
  78a5f0:	mov    edx,0x8
  78a5f5:	mov    rdi,rax
  78a5f8:	call   rbx
  78a5fa:	mov    DWORD PTR [rbp-0x35c],0x0
  78a604:	mov    DWORD PTR [rbp-0x318],0x0
  78a60e:	mov    QWORD PTR [rbp-0x20],0x0
  78a616:	lea    rax,[rbp-0x2f0]
  78a61d:	lea    rsi,[rip+0xc64b54]        # 0x13ef178
  78a624:	mov    rdi,rax
  78a627:	call   0x44b208
  78a62c:	mov    QWORD PTR [rbp-0x20],rax
  78a630:	cmp    QWORD PTR [rbp-0x20],0x0
  78a635:	je     0x78a649
  78a637:	mov    rax,QWORD PTR [rbp-0x20]
  78a63b:	mov    rdi,rax
  78a63e:	call   0x44b298
  78a643:	mov    DWORD PTR [rbp-0x35c],eax
  78a649:	lea    rsi,[rip+0xc64b28]        # 0x13ef178
  78a650:	mov    edi,0x0
  78a655:	call   0x44b208
  78a65a:	mov    QWORD PTR [rbp-0x20],rax
  78a65e:	cmp    QWORD PTR [rbp-0x20],0x0
  78a663:	je     0x78a677
  78a665:	mov    rax,QWORD PTR [rbp-0x20]
  78a669:	mov    rdi,rax
  78a66c:	call   0x44b298
  78a671:	mov    DWORD PTR [rbp-0x318],eax
  78a677:	mov    eax,DWORD PTR [rbp-0x35c]
  78a67d:	mov    edx,DWORD PTR [rbp-0x2c0]
  78a683:	mov    esi,eax
  78a685:	mov    rax,QWORD PTR [rip+0x1703294]        # 0x1e8d920
  78a68c:	mov    rdi,rax
  78a68f:	call   0x792626
  78a694:	mov    eax,DWORD PTR [rbp-0x318]
  78a69a:	mov    edx,DWORD PTR [rbp-0x2c0]
  78a6a0:	mov    esi,eax
  78a6a2:	mov    rax,QWORD PTR [rip+0x1703277]        # 0x1e8d920
  78a6a9:	mov    rdi,rax
  78a6ac:	call   0x792626
  78a6b1:	lea    rax,[rbp-0x2b0]
  78a6b8:	mov    rdi,rax
  78a6bb:	call   0x4bab46
  78a6c0:	mov    rdx,QWORD PTR [rax]
  78a6c3:	add    rdx,0x38
  78a6c7:	mov    rbx,QWORD PTR [rdx]
  78a6ca:	mov    edx,DWORD PTR [rbp-0x30]
  78a6cd:	lea    esi,[rdx+0x1]
  78a6d0:	lea    rdx,[rbp-0x2f0]
  78a6d7:	mov    r9d,0x20
  78a6dd:	mov    r8,rdx
  78a6e0:	lea    rcx,[rip+0xc64a90]        # 0x13ef177
  78a6e7:	mov    edx,0x9
  78a6ec:	mov    rdi,rax
  78a6ef:	call   rbx
  78a6f1:	lea    rax,[rbp-0x2f0]
  78a6f8:	mov    rsi,rax
  78a6fb:	mov    rax,QWORD PTR [rip+0x17022e6]        # 0x1e8c9e8
  78a702:	mov    rdi,rax
  78a705:	call   0x4b3a3a
  78a70a:	mov    DWORD PTR [rbp-0x358],eax
  78a710:	lea    rax,[rbp-0x2b0]
  78a717:	mov    rdi,rax
  78a71a:	call   0x4bab46
  78a71f:	mov    rdx,QWORD PTR [rax]
  78a722:	add    rdx,0x38
  78a726:	mov    rbx,QWORD PTR [rdx]
  78a729:	mov    edx,DWORD PTR [rbp-0x30]
  78a72c:	lea    esi,[rdx+0x1]
  78a72f:	lea    rdx,[rbp-0x2f0]
  78a736:	mov    r9d,0x20
  78a73c:	mov    r8,rdx
  78a73f:	lea    rcx,[rip+0xc64a31]        # 0x13ef177
  78a746:	mov    edx,0xa
  78a74b:	mov    rdi,rax
  78a74e:	call   rbx
  78a750:	lea    rax,[rbp-0x2f0]
  78a757:	mov    rsi,rax
  78a75a:	mov    rax,QWORD PTR [rip+0x1702287]        # 0x1e8c9e8
  78a761:	mov    rdi,rax
  78a764:	call   0x4b3a3a
  78a769:	mov    DWORD PTR [rbp-0x354],eax
  78a76f:	lea    rax,[rbp-0x2b0]
  78a776:	mov    rdi,rax
  78a779:	call   0x4bab46
  78a77e:	mov    rdx,QWORD PTR [rax]
  78a781:	add    rdx,0x38
  78a785:	mov    rbx,QWORD PTR [rdx]
  78a788:	mov    edx,DWORD PTR [rbp-0x30]
  78a78b:	lea    esi,[rdx+0x1]
  78a78e:	lea    rdx,[rbp-0x2f0]
  78a795:	mov    r9d,0x20
  78a79b:	mov    r8,rdx
  78a79e:	lea    rcx,[rip+0xc649d2]        # 0x13ef177
  78a7a5:	mov    edx,0xb
  78a7aa:	mov    rdi,rax
  78a7ad:	call   rbx
  78a7af:	lea    rax,[rbp-0x2f0]
  78a7b6:	mov    rsi,rax
  78a7b9:	mov    rax,QWORD PTR [rip+0x1702228]        # 0x1e8c9e8
  78a7c0:	mov    rdi,rax
  78a7c3:	call   0x4b3a3a
  78a7c8:	mov    DWORD PTR [rbp-0x350],eax
  78a7ce:	lea    rax,[rbp-0x2b0]
  78a7d5:	mov    rdi,rax
  78a7d8:	call   0x4bab46
  78a7dd:	mov    rdx,QWORD PTR [rax]
  78a7e0:	add    rdx,0x38
  78a7e4:	mov    rbx,QWORD PTR [rdx]
  78a7e7:	mov    edx,DWORD PTR [rbp-0x30]
  78a7ea:	lea    esi,[rdx+0x1]
  78a7ed:	lea    rdx,[rbp-0x2f0]
  78a7f4:	mov    r9d,0x20
  78a7fa:	mov    r8,rdx
  78a7fd:	lea    rcx,[rip+0xc64973]        # 0x13ef177
  78a804:	mov    edx,0xc
  78a809:	mov    rdi,rax
  78a80c:	call   rbx
  78a80e:	lea    rax,[rbp-0x2f0]
  78a815:	mov    rsi,rax
  78a818:	mov    rax,QWORD PTR [rip+0x17021c9]        # 0x1e8c9e8
  78a81f:	mov    rdi,rax
  78a822:	call   0x4b3a3a
  78a827:	mov    DWORD PTR [rbp-0x34c],eax
  78a82d:	lea    rax,[rbp-0x2b0]
  78a834:	mov    rdi,rax
  78a837:	call   0x4bab46
  78a83c:	mov    rdx,QWORD PTR [rax]
  78a83f:	add    rdx,0x38
  78a843:	mov    rbx,QWORD PTR [rdx]
  78a846:	mov    edx,DWORD PTR [rbp-0x30]
  78a849:	lea    esi,[rdx+0x1]
  78a84c:	lea    rdx,[rbp-0x2f0]
  78a853:	mov    r9d,0x20
  78a859:	mov    r8,rdx
  78a85c:	lea    rcx,[rip+0xc64914]        # 0x13ef177
  78a863:	mov    edx,0xd
  78a868:	mov    rdi,rax
  78a86b:	call   rbx
  78a86d:	lea    rax,[rbp-0x2f0]
  78a874:	mov    rsi,rax
  78a877:	mov    rax,QWORD PTR [rip+0x170216a]        # 0x1e8c9e8
  78a87e:	mov    rdi,rax
  78a881:	call   0x4b3a3a
  78a886:	mov    DWORD PTR [rbp-0x348],eax
  78a88c:	lea    rax,[rbp-0x2b0]
  78a893:	mov    rdi,rax
  78a896:	call   0x4bab46
  78a89b:	mov    rdx,QWORD PTR [rax]
  78a89e:	add    rdx,0x38
  78a8a2:	mov    rbx,QWORD PTR [rdx]
  78a8a5:	mov    edx,DWORD PTR [rbp-0x30]
  78a8a8:	lea    esi,[rdx+0x1]
  78a8ab:	lea    rdx,[rbp-0x2f0]
  78a8b2:	mov    r9d,0x20
  78a8b8:	mov    r8,rdx
  78a8bb:	lea    rcx,[rip+0xc648b5]        # 0x13ef177
  78a8c2:	mov    edx,0xe
  78a8c7:	mov    rdi,rax
  78a8ca:	call   rbx
  78a8cc:	lea    rax,[rbp-0x2f0]
  78a8d3:	mov    rsi,rax
  78a8d6:	mov    rax,QWORD PTR [rip+0x170210b]        # 0x1e8c9e8
  78a8dd:	mov    rdi,rax
  78a8e0:	call   0x4b3a3a
  78a8e5:	mov    DWORD PTR [rbp-0x344],eax
  78a8eb:	lea    rax,[rbp-0x2b0]
  78a8f2:	mov    rdi,rax
  78a8f5:	call   0x4bab46
  78a8fa:	mov    rdx,QWORD PTR [rax]
  78a8fd:	add    rdx,0x38
  78a901:	mov    rbx,QWORD PTR [rdx]
  78a904:	mov    edx,DWORD PTR [rbp-0x30]
  78a907:	lea    esi,[rdx+0x1]
  78a90a:	lea    rdx,[rbp-0x2f0]
  78a911:	mov    r9d,0x20
  78a917:	mov    r8,rdx
  78a91a:	lea    rcx,[rip+0xc64856]        # 0x13ef177
  78a921:	mov    edx,0xf
  78a926:	mov    rdi,rax
  78a929:	call   rbx
  78a92b:	lea    rax,[rbp-0x2f0]
  78a932:	mov    rsi,rax
  78a935:	mov    rax,QWORD PTR [rip+0x17020ac]        # 0x1e8c9e8
  78a93c:	mov    rdi,rax
  78a93f:	call   0x4b3a3a
  78a944:	mov    DWORD PTR [rbp-0x340],eax
  78a94a:	lea    rax,[rbp-0x2b0]
  78a951:	mov    rdi,rax
  78a954:	call   0x4bab46
  78a959:	mov    rdx,QWORD PTR [rax]
  78a95c:	add    rdx,0x38
  78a960:	mov    rbx,QWORD PTR [rdx]
  78a963:	mov    edx,DWORD PTR [rbp-0x30]
  78a966:	lea    esi,[rdx+0x1]
  78a969:	lea    rdx,[rbp-0x2f0]
  78a970:	mov    r9d,0x20
  78a976:	mov    r8,rdx
  78a979:	lea    rcx,[rip+0xc647f7]        # 0x13ef177
  78a980:	mov    edx,0x10
  78a985:	mov    rdi,rax
  78a988:	call   rbx
  78a98a:	lea    rax,[rbp-0x2f0]
  78a991:	mov    rsi,rax
  78a994:	mov    rax,QWORD PTR [rip+0x170204d]        # 0x1e8c9e8
  78a99b:	mov    rdi,rax
  78a99e:	call   0x4b3a3a
  78a9a3:	mov    DWORD PTR [rbp-0x33c],eax
  78a9a9:	lea    rax,[rbp-0x2b0]
  78a9b0:	mov    rdi,rax
  78a9b3:	call   0x4bab46
  78a9b8:	mov    rdx,QWORD PTR [rax]
  78a9bb:	add    rdx,0x38
  78a9bf:	mov    rbx,QWORD PTR [rdx]
  78a9c2:	mov    edx,DWORD PTR [rbp-0x30]
  78a9c5:	lea    esi,[rdx+0x1]
  78a9c8:	lea    rdx,[rbp-0x2f0]
  78a9cf:	mov    r9d,0x20
  78a9d5:	mov    r8,rdx
  78a9d8:	lea    rcx,[rip+0xc64798]        # 0x13ef177
  78a9df:	mov    edx,0x11
  78a9e4:	mov    rdi,rax
  78a9e7:	call   rbx
  78a9e9:	lea    rax,[rbp-0x2f0]
  78a9f0:	mov    rsi,rax
  78a9f3:	mov    rax,QWORD PTR [rip+0x1701fee]        # 0x1e8c9e8
  78a9fa:	mov    rdi,rax
  78a9fd:	call   0x4b3a3a
  78aa02:	mov    DWORD PTR [rbp-0x338],eax
  78aa08:	lea    rax,[rbp-0x2b0]
  78aa0f:	mov    rdi,rax
  78aa12:	call   0x4bab46
  78aa17:	mov    rdx,QWORD PTR [rax]
  78aa1a:	add    rdx,0x38
  78aa1e:	mov    rbx,QWORD PTR [rdx]
  78aa21:	mov    edx,DWORD PTR [rbp-0x30]
  78aa24:	lea    esi,[rdx+0x1]
  78aa27:	lea    rdx,[rbp-0x2f0]
  78aa2e:	mov    r9d,0x20
  78aa34:	mov    r8,rdx
  78aa37:	lea    rcx,[rip+0xc64739]        # 0x13ef177
  78aa3e:	mov    edx,0x12
  78aa43:	mov    rdi,rax
  78aa46:	call   rbx
  78aa48:	lea    rax,[rbp-0x2f0]
  78aa4f:	mov    rsi,rax
  78aa52:	mov    rax,QWORD PTR [rip+0x1701f8f]        # 0x1e8c9e8
  78aa59:	mov    rdi,rax
  78aa5c:	call   0x4b3a3a
  78aa61:	mov    DWORD PTR [rbp-0x334],eax
  78aa67:	jmp    0x78ba39
  78aa6c:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78aa73:	cmp    al,0x2
  78aa75:	jne    0x78add2
  78aa7b:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78aa82:	cmp    al,0x10
  78aa84:	je     0x78aaa0
  78aa86:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78aa8d:	cmp    al,0x11
  78aa8f:	je     0x78aaa0
  78aa91:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78aa98:	cmp    al,0x96
  78aa9a:	jne    0x78add2
  78aaa0:	lea    rax,[rbp-0x2b0]
  78aaa7:	mov    rdi,rax
  78aaaa:	call   0x4bab46
  78aaaf:	mov    rdx,QWORD PTR [rax]
  78aab2:	add    rdx,0x50
  78aab6:	mov    rbx,QWORD PTR [rdx]
  78aab9:	mov    edx,DWORD PTR [rbp-0x30]
  78aabc:	lea    esi,[rdx+0x1]
  78aabf:	lea    rdx,[rbp-0x410]
  78aac6:	add    rdx,0xb4
  78aacd:	mov    r8,rdx
  78aad0:	mov    ecx,0x0
  78aad5:	mov    edx,0x8
  78aada:	mov    rdi,rax
  78aadd:	call   rbx
  78aadf:	lea    rax,[rbp-0x2b0]
  78aae6:	mov    rdi,rax
  78aae9:	call   0x4bab46
  78aaee:	mov    rdx,QWORD PTR [rax]
  78aaf1:	add    rdx,0x50
  78aaf5:	mov    rbx,QWORD PTR [rdx]
  78aaf8:	mov    edx,DWORD PTR [rbp-0x30]
  78aafb:	lea    esi,[rdx+0x1]
  78aafe:	lea    rdx,[rbp-0x410]
  78ab05:	add    rdx,0xb8
  78ab0c:	mov    r8,rdx
  78ab0f:	mov    ecx,0x0
  78ab14:	mov    edx,0x9
  78ab19:	mov    rdi,rax
  78ab1c:	call   rbx
  78ab1e:	lea    rax,[rbp-0x2b0]
  78ab25:	mov    rdi,rax
  78ab28:	call   0x4bab46
  78ab2d:	mov    rdx,QWORD PTR [rax]
  78ab30:	add    rdx,0x50
  78ab34:	mov    rbx,QWORD PTR [rdx]
  78ab37:	mov    edx,DWORD PTR [rbp-0x30]
  78ab3a:	lea    esi,[rdx+0x1]
  78ab3d:	lea    rdx,[rbp-0x410]
  78ab44:	add    rdx,0xbc
  78ab4b:	mov    r8,rdx
  78ab4e:	mov    ecx,0x0
  78ab53:	mov    edx,0xa
  78ab58:	mov    rdi,rax
  78ab5b:	call   rbx
  78ab5d:	lea    rax,[rbp-0x2b0]
  78ab64:	mov    rdi,rax
  78ab67:	call   0x4bab46
  78ab6c:	mov    rdx,QWORD PTR [rax]
  78ab6f:	add    rdx,0x50
  78ab73:	mov    rbx,QWORD PTR [rdx]
  78ab76:	mov    edx,DWORD PTR [rbp-0x30]
  78ab79:	lea    esi,[rdx+0x1]
  78ab7c:	lea    rdx,[rbp-0x410]
  78ab83:	add    rdx,0xc0
  78ab8a:	mov    r8,rdx
  78ab8d:	mov    ecx,0x0
  78ab92:	mov    edx,0xb
  78ab97:	mov    rdi,rax
  78ab9a:	call   rbx
  78ab9c:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78aba3:	cmp    al,0x11
  78aba5:	jne    0x78ad64
  78abab:	lea    rax,[rbp-0x2b0]
  78abb2:	mov    rdi,rax
  78abb5:	call   0x4bab46
  78abba:	mov    rdx,QWORD PTR [rax]
  78abbd:	add    rdx,0x50
  78abc1:	mov    rbx,QWORD PTR [rdx]
  78abc4:	mov    edx,DWORD PTR [rbp-0x30]
  78abc7:	lea    esi,[rdx+0x1]
  78abca:	lea    rdx,[rbp-0x410]
  78abd1:	add    rdx,0xc4
  78abd8:	mov    r8,rdx
  78abdb:	mov    ecx,0x0
  78abe0:	mov    edx,0xc
  78abe5:	mov    rdi,rax
  78abe8:	call   rbx
  78abea:	lea    rax,[rbp-0x2b0]
  78abf1:	mov    rdi,rax
  78abf4:	call   0x4bab46
  78abf9:	mov    rdx,QWORD PTR [rax]
  78abfc:	add    rdx,0x50
  78ac00:	mov    rbx,QWORD PTR [rdx]
  78ac03:	mov    edx,DWORD PTR [rbp-0x30]
  78ac06:	lea    esi,[rdx+0x1]
  78ac09:	lea    rdx,[rbp-0x410]
  78ac10:	add    rdx,0xc8
  78ac17:	mov    r8,rdx
  78ac1a:	mov    ecx,0x0
  78ac1f:	mov    edx,0xd
  78ac24:	mov    rdi,rax
  78ac27:	call   rbx
  78ac29:	lea    rax,[rbp-0x2b0]
  78ac30:	mov    rdi,rax
  78ac33:	call   0x4bab46
  78ac38:	mov    rdx,QWORD PTR [rax]
  78ac3b:	add    rdx,0x50
  78ac3f:	mov    rbx,QWORD PTR [rdx]
  78ac42:	mov    edx,DWORD PTR [rbp-0x30]
  78ac45:	lea    esi,[rdx+0x1]
  78ac48:	lea    rdx,[rbp-0x410]
  78ac4f:	add    rdx,0xcc
  78ac56:	mov    r8,rdx
  78ac59:	mov    ecx,0x0
  78ac5e:	mov    edx,0xe
  78ac63:	mov    rdi,rax
  78ac66:	call   rbx
  78ac68:	lea    rax,[rbp-0x2b0]
  78ac6f:	mov    rdi,rax
  78ac72:	call   0x4bab46
  78ac77:	mov    rdx,QWORD PTR [rax]
  78ac7a:	add    rdx,0x50
  78ac7e:	mov    rbx,QWORD PTR [rdx]
  78ac81:	mov    edx,DWORD PTR [rbp-0x30]
  78ac84:	lea    esi,[rdx+0x1]
  78ac87:	lea    rdx,[rbp-0x410]
  78ac8e:	add    rdx,0xd0
  78ac95:	mov    r8,rdx
  78ac98:	mov    ecx,0x0
  78ac9d:	mov    edx,0xf
  78aca2:	mov    rdi,rax
  78aca5:	call   rbx
  78aca7:	lea    rax,[rbp-0x2b0]
  78acae:	mov    rdi,rax
  78acb1:	call   0x4bab46
  78acb6:	mov    rdx,QWORD PTR [rax]
  78acb9:	add    rdx,0x50
  78acbd:	mov    rbx,QWORD PTR [rdx]
  78acc0:	mov    edx,DWORD PTR [rbp-0x30]
  78acc3:	lea    esi,[rdx+0x1]
  78acc6:	lea    rdx,[rbp-0x410]
  78accd:	add    rdx,0xd4
  78acd4:	mov    r8,rdx
  78acd7:	mov    ecx,0x0
  78acdc:	mov    edx,0x10
  78ace1:	mov    rdi,rax
  78ace4:	call   rbx
  78ace6:	lea    rax,[rbp-0x2b0]
  78aced:	mov    rdi,rax
  78acf0:	call   0x4bab46
  78acf5:	mov    rdx,QWORD PTR [rax]
  78acf8:	add    rdx,0x50
  78acfc:	mov    rbx,QWORD PTR [rdx]
  78acff:	mov    edx,DWORD PTR [rbp-0x30]
  78ad02:	lea    esi,[rdx+0x1]
  78ad05:	lea    rdx,[rbp-0x410]
  78ad0c:	add    rdx,0xd8
  78ad13:	mov    r8,rdx
  78ad16:	mov    ecx,0x0
  78ad1b:	mov    edx,0x11
  78ad20:	mov    rdi,rax
  78ad23:	call   rbx
  78ad25:	lea    rax,[rbp-0x2b0]
  78ad2c:	mov    rdi,rax
  78ad2f:	call   0x4bab46
  78ad34:	mov    rdx,QWORD PTR [rax]
  78ad37:	add    rdx,0x50
  78ad3b:	mov    rbx,QWORD PTR [rdx]
  78ad3e:	mov    edx,DWORD PTR [rbp-0x30]
  78ad41:	lea    esi,[rdx+0x1]
  78ad44:	lea    rdx,[rbp-0x410]
  78ad4b:	add    rdx,0xdc
  78ad52:	mov    r8,rdx
  78ad55:	mov    ecx,0x0
  78ad5a:	mov    edx,0x12
  78ad5f:	mov    rdi,rax
  78ad62:	call   rbx
  78ad64:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78ad6b:	cmp    al,0x10
  78ad6d:	jne    0x78ad99
  78ad6f:	mov    edx,DWORD PTR [rbp-0x360]
  78ad75:	movzx  eax,WORD PTR [rbp-0x2be]
  78ad7c:	movzx  eax,ax
  78ad7f:	mov    esi,eax
  78ad81:	mov    rax,QWORD PTR [rip+0x1703740]        # 0x1e8e4c8
  78ad88:	lea    rdi,[rax+0x12e288]
  78ad8f:	call   0x942d9c
  78ad94:	jmp    0x78ba39
  78ad99:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78ada0:	cmp    al,0x11
  78ada2:	jne    0x78ba38
  78ada8:	mov    edx,DWORD PTR [rbp-0x334]
  78adae:	movzx  eax,WORD PTR [rbp-0x2be]
  78adb5:	movzx  eax,ax
  78adb8:	mov    esi,eax
  78adba:	mov    rax,QWORD PTR [rip+0x1703707]        # 0x1e8e4c8
  78adc1:	lea    rdi,[rax+0x12e288]
  78adc8:	call   0x7925ce
  78adcd:	jmp    0x78ba39
  78add2:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78add9:	cmp    al,0x2
  78addb:	jne    0x78af31
  78ade1:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78ade8:	cmp    al,0x14
  78adea:	jne    0x78af31
  78adf0:	lea    rax,[rbp-0x2b0]
  78adf7:	mov    rdi,rax
  78adfa:	call   0x4bab46
  78adff:	mov    rdx,QWORD PTR [rax]
  78ae02:	add    rdx,0x38
  78ae06:	mov    rbx,QWORD PTR [rdx]
  78ae09:	mov    edx,DWORD PTR [rbp-0x30]
  78ae0c:	lea    esi,[rdx+0x1]
  78ae0f:	lea    rdx,[rbp-0x2f0]
  78ae16:	mov    r9d,0x20
  78ae1c:	mov    r8,rdx
  78ae1f:	lea    rcx,[rip+0xc64351]        # 0x13ef177
  78ae26:	mov    edx,0x8
  78ae2b:	mov    rdi,rax
  78ae2e:	call   rbx
  78ae30:	lea    rax,[rbp-0x2f0]
  78ae37:	mov    rsi,rax
  78ae3a:	mov    rax,QWORD PTR [rip+0x1701ba7]        # 0x1e8c9e8
  78ae41:	mov    rdi,rax
  78ae44:	call   0x4b3a3a
  78ae49:	mov    DWORD PTR [rbp-0x35c],eax
  78ae4f:	lea    rax,[rbp-0x2b0]
  78ae56:	mov    rdi,rax
  78ae59:	call   0x4bab46
  78ae5e:	mov    rdx,QWORD PTR [rax]
  78ae61:	add    rdx,0x38
  78ae65:	mov    rbx,QWORD PTR [rdx]
  78ae68:	mov    edx,DWORD PTR [rbp-0x30]
  78ae6b:	lea    esi,[rdx+0x1]
  78ae6e:	lea    rdx,[rbp-0x2f0]
  78ae75:	mov    r9d,0x20
  78ae7b:	mov    r8,rdx
  78ae7e:	lea    rcx,[rip+0xc642f2]        # 0x13ef177
  78ae85:	mov    edx,0x9
  78ae8a:	mov    rdi,rax
  78ae8d:	call   rbx
  78ae8f:	lea    rax,[rbp-0x2f0]
  78ae96:	mov    rsi,rax
  78ae99:	mov    rax,QWORD PTR [rip+0x1701b48]        # 0x1e8c9e8
  78aea0:	mov    rdi,rax
  78aea3:	call   0x4b3a3a
  78aea8:	mov    DWORD PTR [rbp-0x358],eax
  78aeae:	lea    rax,[rbp-0x2b0]
  78aeb5:	mov    rdi,rax
  78aeb8:	call   0x4bab46
  78aebd:	mov    rdx,QWORD PTR [rax]
  78aec0:	add    rdx,0x50
  78aec4:	mov    rbx,QWORD PTR [rdx]
  78aec7:	mov    edx,DWORD PTR [rbp-0x30]
  78aeca:	lea    esi,[rdx+0x1]
  78aecd:	lea    rdx,[rbp-0x410]
  78aed4:	add    rdx,0xbc
  78aedb:	mov    r8,rdx
  78aede:	mov    ecx,0x0
  78aee3:	mov    edx,0xa
  78aee8:	mov    rdi,rax
  78aeeb:	call   rbx
  78aeed:	lea    rax,[rbp-0x2b0]
  78aef4:	mov    rdi,rax
  78aef7:	call   0x4bab46
  78aefc:	mov    rdx,QWORD PTR [rax]
  78aeff:	add    rdx,0x50
  78af03:	mov    rbx,QWORD PTR [rdx]
  78af06:	mov    edx,DWORD PTR [rbp-0x30]
  78af09:	lea    esi,[rdx+0x1]
  78af0c:	lea    rdx,[rbp-0x410]
  78af13:	add    rdx,0xc0
  78af1a:	mov    r8,rdx
  78af1d:	mov    ecx,0x0
  78af22:	mov    edx,0xb
  78af27:	mov    rdi,rax
  78af2a:	call   rbx
  78af2c:	jmp    0x78ba39
  78af31:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78af38:	test   al,al
  78af3a:	jne    0x78b0ec
  78af40:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78af47:	cmp    al,0x70
  78af49:	jbe    0x78b0ec
  78af4f:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78af56:	cmp    al,0x74
  78af58:	ja     0x78b0ec
  78af5e:	lea    rax,[rbp-0x2b0]
  78af65:	mov    rdi,rax
  78af68:	call   0x4bab46
  78af6d:	mov    rdx,QWORD PTR [rax]
  78af70:	add    rdx,0x50
  78af74:	mov    rbx,QWORD PTR [rdx]
  78af77:	mov    edx,DWORD PTR [rbp-0x30]
  78af7a:	lea    esi,[rdx+0x1]
  78af7d:	lea    rdx,[rbp-0x410]
  78af84:	add    rdx,0xb8
  78af8b:	mov    r8,rdx
  78af8e:	mov    ecx,0x0
  78af93:	mov    edx,0x8
  78af98:	mov    rdi,rax
  78af9b:	call   rbx
  78af9d:	lea    rax,[rbp-0x2b0]
  78afa4:	mov    rdi,rax
  78afa7:	call   0x4bab46
  78afac:	mov    rdx,QWORD PTR [rax]
  78afaf:	add    rdx,0x50
  78afb3:	mov    rbx,QWORD PTR [rdx]
  78afb6:	mov    edx,DWORD PTR [rbp-0x30]
  78afb9:	lea    esi,[rdx+0x1]
  78afbc:	lea    rdx,[rbp-0x410]
  78afc3:	add    rdx,0xbc
  78afca:	mov    r8,rdx
  78afcd:	mov    ecx,0x0
  78afd2:	mov    edx,0x9
  78afd7:	mov    rdi,rax
  78afda:	call   rbx
  78afdc:	lea    rax,[rbp-0x2b0]
  78afe3:	mov    rdi,rax
  78afe6:	call   0x4bab46
  78afeb:	mov    rdx,QWORD PTR [rax]
  78afee:	add    rdx,0x50
  78aff2:	mov    rbx,QWORD PTR [rdx]
  78aff5:	mov    edx,DWORD PTR [rbp-0x30]
  78aff8:	lea    esi,[rdx+0x1]
  78affb:	lea    rdx,[rbp-0x410]
  78b002:	add    rdx,0xcc
  78b009:	mov    r8,rdx
  78b00c:	mov    ecx,0x0
  78b011:	mov    edx,0xe
  78b016:	mov    rdi,rax
  78b019:	call   rbx
  78b01b:	lea    rax,[rbp-0x2b0]
  78b022:	mov    rdi,rax
  78b025:	call   0x4bab46
  78b02a:	mov    rdx,QWORD PTR [rax]
  78b02d:	add    rdx,0x50
  78b031:	mov    rbx,QWORD PTR [rdx]
  78b034:	mov    edx,DWORD PTR [rbp-0x30]
  78b037:	lea    esi,[rdx+0x1]
  78b03a:	lea    rdx,[rbp-0x410]
  78b041:	add    rdx,0xd0
  78b048:	mov    r8,rdx
  78b04b:	mov    ecx,0x0
  78b050:	mov    edx,0xf
  78b055:	mov    rdi,rax
  78b058:	call   rbx
  78b05a:	lea    rax,[rbp-0x2b0]
  78b061:	mov    rdi,rax
  78b064:	call   0x4bab46
  78b069:	mov    rdx,QWORD PTR [rax]
  78b06c:	add    rdx,0x50
  78b070:	mov    rbx,QWORD PTR [rdx]
  78b073:	mov    edx,DWORD PTR [rbp-0x30]
  78b076:	lea    esi,[rdx+0x1]
  78b079:	lea    rdx,[rbp-0x410]
  78b080:	add    rdx,0xd4
  78b087:	mov    r8,rdx
  78b08a:	mov    ecx,0x0
  78b08f:	mov    edx,0x10
  78b094:	mov    rdi,rax
  78b097:	call   rbx
  78b099:	lea    rax,[rbp-0x2b0]
  78b0a0:	mov    rdi,rax
  78b0a3:	call   0x4bab46
  78b0a8:	mov    rdx,QWORD PTR [rax]
  78b0ab:	add    rdx,0x50
  78b0af:	mov    rbx,QWORD PTR [rdx]
  78b0b2:	mov    edx,DWORD PTR [rbp-0x30]
  78b0b5:	lea    esi,[rdx+0x1]
  78b0b8:	lea    rdx,[rbp-0x410]
  78b0bf:	add    rdx,0xd8
  78b0c6:	mov    r8,rdx
  78b0c9:	mov    ecx,0x0
  78b0ce:	mov    edx,0x11
  78b0d3:	mov    rdi,rax
  78b0d6:	call   rbx
  78b0d8:	mov    eax,DWORD PTR [rbp-0x338]
  78b0de:	sub    eax,0x1
  78b0e1:	mov    DWORD PTR [rbp-0x338],eax
  78b0e7:	jmp    0x78ba39
  78b0ec:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78b0f3:	test   al,al
  78b0f5:	jne    0x78b20a
  78b0fb:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78b102:	cmp    al,0x76
  78b104:	jbe    0x78b20a
  78b10a:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78b111:	cmp    al,0x79
  78b113:	ja     0x78b20a
  78b119:	lea    rax,[rbp-0x2b0]
  78b120:	mov    rdi,rax
  78b123:	call   0x4bab46
  78b128:	mov    rdx,QWORD PTR [rax]
  78b12b:	add    rdx,0x38
  78b12f:	mov    rbx,QWORD PTR [rdx]
  78b132:	mov    edx,DWORD PTR [rbp-0x30]
  78b135:	lea    esi,[rdx+0x1]
  78b138:	lea    rdx,[rbp-0x2f0]
  78b13f:	mov    r9d,0x20
  78b145:	mov    r8,rdx
  78b148:	lea    rcx,[rip+0xc64028]        # 0x13ef177
  78b14f:	mov    edx,0x8
  78b154:	mov    rdi,rax
  78b157:	call   rbx
  78b159:	lea    rax,[rbp-0x2f0]
  78b160:	mov    rsi,rax
  78b163:	mov    rax,QWORD PTR [rip+0x170187e]        # 0x1e8c9e8
  78b16a:	mov    rdi,rax
  78b16d:	call   0x4b3a3a
  78b172:	mov    DWORD PTR [rbp-0x358],eax
  78b178:	lea    rax,[rbp-0x2b0]
  78b17f:	mov    rdi,rax
  78b182:	call   0x4bab46
  78b187:	mov    rdx,QWORD PTR [rax]
  78b18a:	add    rdx,0x50
  78b18e:	mov    rbx,QWORD PTR [rdx]
  78b191:	mov    edx,DWORD PTR [rbp-0x30]
  78b194:	lea    esi,[rdx+0x1]
  78b197:	lea    rdx,[rbp-0x410]
  78b19e:	add    rdx,0xd4
  78b1a5:	mov    r8,rdx
  78b1a8:	mov    ecx,0x0
  78b1ad:	mov    edx,0x10
  78b1b2:	mov    rdi,rax
  78b1b5:	call   rbx
  78b1b7:	lea    rax,[rbp-0x2b0]
  78b1be:	mov    rdi,rax
  78b1c1:	call   0x4bab46
  78b1c6:	mov    rdx,QWORD PTR [rax]
  78b1c9:	add    rdx,0x50
  78b1cd:	mov    rbx,QWORD PTR [rdx]
  78b1d0:	mov    edx,DWORD PTR [rbp-0x30]
  78b1d3:	lea    esi,[rdx+0x1]
  78b1d6:	lea    rdx,[rbp-0x410]
  78b1dd:	add    rdx,0xd8
  78b1e4:	mov    r8,rdx
  78b1e7:	mov    ecx,0x0
  78b1ec:	mov    edx,0x11
  78b1f1:	mov    rdi,rax
  78b1f4:	call   rbx
  78b1f6:	mov    eax,DWORD PTR [rbp-0x338]
  78b1fc:	sub    eax,0x1
  78b1ff:	mov    DWORD PTR [rbp-0x338],eax
  78b205:	jmp    0x78ba39
  78b20a:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78b211:	cmp    al,0x1
  78b213:	je     0x78b23e
  78b215:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78b21c:	cmp    al,0x2
  78b21e:	jne    0x78b4bf
  78b224:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78b22b:	cmp    al,0xb
  78b22d:	je     0x78b23e
  78b22f:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78b236:	cmp    al,0xf
  78b238:	jne    0x78b4bf
  78b23e:	lea    rax,[rbp-0x2b0]
  78b245:	mov    rdi,rax
  78b248:	call   0x4bab46
  78b24d:	mov    rdx,QWORD PTR [rax]
  78b250:	add    rdx,0x38
  78b254:	mov    rbx,QWORD PTR [rdx]
  78b257:	mov    edx,DWORD PTR [rbp-0x30]
  78b25a:	lea    esi,[rdx+0x1]
  78b25d:	lea    rdx,[rbp-0x2f0]
  78b264:	mov    r9d,0x20
  78b26a:	mov    r8,rdx
  78b26d:	lea    rcx,[rip+0xc63f03]        # 0x13ef177
  78b274:	mov    edx,0x8
  78b279:	mov    rdi,rax
  78b27c:	call   rbx
  78b27e:	lea    rax,[rbp-0x2f0]
  78b285:	mov    rsi,rax
  78b288:	mov    rax,QWORD PTR [rip+0x1701759]        # 0x1e8c9e8
  78b28f:	lea    rdi,[rax+0x38]
  78b293:	call   0x70f2d4
  78b298:	mov    DWORD PTR [rbp-0x35c],eax
  78b29e:	lea    rax,[rbp-0x2b0]
  78b2a5:	mov    rdi,rax
  78b2a8:	call   0x4bab46
  78b2ad:	mov    rdx,QWORD PTR [rax]
  78b2b0:	add    rdx,0x50
  78b2b4:	mov    rbx,QWORD PTR [rdx]
  78b2b7:	mov    edx,DWORD PTR [rbp-0x30]
  78b2ba:	lea    esi,[rdx+0x1]
  78b2bd:	lea    rdx,[rbp-0x410]
  78b2c4:	add    rdx,0xb8
  78b2cb:	mov    r8,rdx
  78b2ce:	mov    ecx,0x0
  78b2d3:	mov    edx,0x9
  78b2d8:	mov    rdi,rax
  78b2db:	call   rbx
  78b2dd:	lea    rax,[rbp-0x2b0]
  78b2e4:	mov    rdi,rax
  78b2e7:	call   0x4bab46
  78b2ec:	mov    rdx,QWORD PTR [rax]
  78b2ef:	add    rdx,0x38
  78b2f3:	mov    rbx,QWORD PTR [rdx]
  78b2f6:	mov    edx,DWORD PTR [rbp-0x30]
  78b2f9:	lea    esi,[rdx+0x1]
  78b2fc:	lea    rdx,[rbp-0x2f0]
  78b303:	mov    r9d,0x20
  78b309:	mov    r8,rdx
  78b30c:	lea    rcx,[rip+0xc63e64]        # 0x13ef177
  78b313:	mov    edx,0xa
  78b318:	mov    rdi,rax
  78b31b:	call   rbx
  78b31d:	lea    rax,[rbp-0x2f0]
  78b324:	mov    rsi,rax
  78b327:	mov    rax,QWORD PTR [rip+0x17016ba]        # 0x1e8c9e8
  78b32e:	lea    rdi,[rax+0x38]
  78b332:	call   0x70f2d4
  78b337:	mov    DWORD PTR [rbp-0x354],eax
  78b33d:	lea    rax,[rbp-0x2b0]
  78b344:	mov    rdi,rax
  78b347:	call   0x4bab46
  78b34c:	mov    rdx,QWORD PTR [rax]
  78b34f:	add    rdx,0x50
  78b353:	mov    rbx,QWORD PTR [rdx]
  78b356:	mov    edx,DWORD PTR [rbp-0x30]
  78b359:	lea    esi,[rdx+0x1]
  78b35c:	lea    rdx,[rbp-0x410]
  78b363:	add    rdx,0xc0
  78b36a:	mov    r8,rdx
  78b36d:	mov    ecx,0x0
  78b372:	mov    edx,0xb
  78b377:	mov    rdi,rax
  78b37a:	call   rbx
  78b37c:	lea    rax,[rbp-0x2b0]
  78b383:	mov    rdi,rax
  78b386:	call   0x4bab46
  78b38b:	mov    rdx,QWORD PTR [rax]
  78b38e:	add    rdx,0x38
  78b392:	mov    rbx,QWORD PTR [rdx]
  78b395:	mov    edx,DWORD PTR [rbp-0x30]
  78b398:	lea    esi,[rdx+0x1]
  78b39b:	lea    rdx,[rbp-0x2f0]
  78b3a2:	mov    r9d,0x20
  78b3a8:	mov    r8,rdx
  78b3ab:	lea    rcx,[rip+0xc63dc5]        # 0x13ef177
  78b3b2:	mov    edx,0xc
  78b3b7:	mov    rdi,rax
  78b3ba:	call   rbx
  78b3bc:	lea    rax,[rbp-0x2f0]
  78b3c3:	mov    rsi,rax
  78b3c6:	mov    rax,QWORD PTR [rip+0x170161b]        # 0x1e8c9e8
  78b3cd:	lea    rdi,[rax+0x38]
  78b3d1:	call   0x70f2d4
  78b3d6:	mov    DWORD PTR [rbp-0x34c],eax
  78b3dc:	lea    rax,[rbp-0x2b0]
  78b3e3:	mov    rdi,rax
  78b3e6:	call   0x4bab46
  78b3eb:	mov    rdx,QWORD PTR [rax]
  78b3ee:	add    rdx,0x50
  78b3f2:	mov    rbx,QWORD PTR [rdx]
  78b3f5:	mov    edx,DWORD PTR [rbp-0x30]
  78b3f8:	lea    esi,[rdx+0x1]
  78b3fb:	lea    rdx,[rbp-0x410]
  78b402:	add    rdx,0xc8
  78b409:	mov    r8,rdx
  78b40c:	mov    ecx,0x0
  78b411:	mov    edx,0xd
  78b416:	mov    rdi,rax
  78b419:	call   rbx
  78b41b:	lea    rax,[rbp-0x2b0]
  78b422:	mov    rdi,rax
  78b425:	call   0x4bab46
  78b42a:	mov    rdx,QWORD PTR [rax]
  78b42d:	add    rdx,0x38
  78b431:	mov    rbx,QWORD PTR [rdx]
  78b434:	mov    edx,DWORD PTR [rbp-0x30]
  78b437:	lea    esi,[rdx+0x1]
  78b43a:	lea    rdx,[rbp-0x2f0]
  78b441:	mov    r9d,0x20
  78b447:	mov    r8,rdx
  78b44a:	lea    rcx,[rip+0xc63d26]        # 0x13ef177
  78b451:	mov    edx,0xe
  78b456:	mov    rdi,rax
  78b459:	call   rbx
  78b45b:	lea    rax,[rbp-0x2f0]
  78b462:	mov    rsi,rax
  78b465:	mov    rax,QWORD PTR [rip+0x170157c]        # 0x1e8c9e8
  78b46c:	lea    rdi,[rax+0x38]
  78b470:	call   0x70f2d4
  78b475:	mov    DWORD PTR [rbp-0x344],eax
  78b47b:	lea    rax,[rbp-0x2b0]
  78b482:	mov    rdi,rax
  78b485:	call   0x4bab46
  78b48a:	mov    rdx,QWORD PTR [rax]
  78b48d:	add    rdx,0x50
  78b491:	mov    rbx,QWORD PTR [rdx]
  78b494:	mov    edx,DWORD PTR [rbp-0x30]
  78b497:	lea    esi,[rdx+0x1]
  78b49a:	lea    rdx,[rbp-0x410]
  78b4a1:	add    rdx,0xd0
  78b4a8:	mov    r8,rdx
  78b4ab:	mov    ecx,0x0
  78b4b0:	mov    edx,0xf
  78b4b5:	mov    rdi,rax
  78b4b8:	call   rbx
  78b4ba:	jmp    0x78b87f
  78b4bf:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78b4c6:	test   al,al
  78b4c8:	jne    0x78b627
  78b4ce:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78b4d5:	cmp    al,0x7a
  78b4d7:	jne    0x78b627
  78b4dd:	mov    DWORD PTR [rbp-0x35c],0x64
  78b4e7:	lea    rax,[rbp-0x2b0]
  78b4ee:	mov    rdi,rax
  78b4f1:	call   0x4bab46
  78b4f6:	mov    rdx,QWORD PTR [rax]
  78b4f9:	add    rdx,0x50
  78b4fd:	mov    rbx,QWORD PTR [rdx]
  78b500:	mov    edx,DWORD PTR [rbp-0x30]
  78b503:	lea    esi,[rdx+0x1]
  78b506:	lea    rdx,[rbp-0x410]
  78b50d:	add    rdx,0xc0
  78b514:	mov    r8,rdx
  78b517:	mov    ecx,0x0
  78b51c:	mov    edx,0x9
  78b521:	mov    rdi,rax
  78b524:	call   rbx
  78b526:	lea    rax,[rbp-0x2b0]
  78b52d:	mov    rdi,rax
  78b530:	call   0x4bab46
  78b535:	mov    rdx,QWORD PTR [rax]
  78b538:	add    rdx,0x50
  78b53c:	mov    rbx,QWORD PTR [rdx]
  78b53f:	mov    edx,DWORD PTR [rbp-0x30]
  78b542:	lea    esi,[rdx+0x1]
  78b545:	lea    rdx,[rbp-0x410]
  78b54c:	add    rdx,0xbc
  78b553:	mov    r8,rdx
  78b556:	mov    ecx,0x0
  78b55b:	mov    edx,0xa
  78b560:	mov    rdi,rax
  78b563:	call   rbx
  78b565:	lea    rax,[rbp-0x2b0]
  78b56c:	mov    rdi,rax
  78b56f:	call   0x4bab46
  78b574:	mov    rdx,QWORD PTR [rax]
  78b577:	add    rdx,0x50
  78b57b:	mov    rbx,QWORD PTR [rdx]
  78b57e:	mov    edx,DWORD PTR [rbp-0x30]
  78b581:	lea    esi,[rdx+0x1]
  78b584:	lea    rdx,[rbp-0x410]
  78b58b:	add    rdx,0xc4
  78b592:	mov    r8,rdx
  78b595:	mov    ecx,0x0
  78b59a:	mov    edx,0xb
  78b59f:	mov    rdi,rax
  78b5a2:	call   rbx
  78b5a4:	lea    rax,[rbp-0x2b0]
  78b5ab:	mov    rdi,rax
  78b5ae:	call   0x4bab46
  78b5b3:	mov    rdx,QWORD PTR [rax]
  78b5b6:	add    rdx,0x50
  78b5ba:	mov    rbx,QWORD PTR [rdx]
  78b5bd:	mov    edx,DWORD PTR [rbp-0x30]
  78b5c0:	lea    esi,[rdx+0x1]
  78b5c3:	lea    rdx,[rbp-0x410]
  78b5ca:	add    rdx,0xcc
  78b5d1:	mov    r8,rdx
  78b5d4:	mov    ecx,0x0
  78b5d9:	mov    edx,0xe
  78b5de:	mov    rdi,rax
  78b5e1:	call   rbx
  78b5e3:	lea    rax,[rbp-0x2b0]
  78b5ea:	mov    rdi,rax
  78b5ed:	call   0x4bab46
  78b5f2:	mov    rdx,QWORD PTR [rax]
  78b5f5:	add    rdx,0x50
  78b5f9:	mov    rbx,QWORD PTR [rdx]
  78b5fc:	mov    edx,DWORD PTR [rbp-0x30]
  78b5ff:	lea    esi,[rdx+0x1]
  78b602:	lea    rdx,[rbp-0x410]
  78b609:	add    rdx,0xd0
  78b610:	mov    r8,rdx
  78b613:	mov    ecx,0x0
  78b618:	mov    edx,0xf
  78b61d:	mov    rdi,rax
  78b620:	call   rbx
  78b622:	jmp    0x78b87f
  78b627:	lea    rax,[rbp-0x2b0]
  78b62e:	mov    rdi,rax
  78b631:	call   0x4bab46
  78b636:	mov    rdx,QWORD PTR [rax]
  78b639:	add    rdx,0x50
  78b63d:	mov    rbx,QWORD PTR [rdx]
  78b640:	mov    edx,DWORD PTR [rbp-0x30]
  78b643:	lea    esi,[rdx+0x1]
  78b646:	lea    rdx,[rbp-0x410]
  78b64d:	add    rdx,0xb4
  78b654:	mov    r8,rdx
  78b657:	mov    ecx,0x0
  78b65c:	mov    edx,0x8
  78b661:	mov    rdi,rax
  78b664:	call   rbx
  78b666:	lea    rax,[rbp-0x2b0]
  78b66d:	mov    rdi,rax
  78b670:	call   0x4bab46
  78b675:	mov    rdx,QWORD PTR [rax]
  78b678:	add    rdx,0x38
  78b67c:	mov    rbx,QWORD PTR [rdx]
  78b67f:	mov    edx,DWORD PTR [rbp-0x30]
  78b682:	lea    esi,[rdx+0x1]
  78b685:	lea    rdx,[rbp-0x2f0]
  78b68c:	mov    r9d,0x20
  78b692:	mov    r8,rdx
  78b695:	lea    rcx,[rip+0xc63adb]        # 0x13ef177
  78b69c:	mov    edx,0x9
  78b6a1:	mov    rdi,rax
  78b6a4:	call   rbx
  78b6a6:	lea    rax,[rbp-0x2f0]
  78b6ad:	mov    rsi,rax
  78b6b0:	mov    rax,QWORD PTR [rip+0x1701331]        # 0x1e8c9e8
  78b6b7:	mov    rdi,rax
  78b6ba:	call   0x4b3a3a
  78b6bf:	mov    DWORD PTR [rbp-0x358],eax
  78b6c5:	lea    rax,[rbp-0x2b0]
  78b6cc:	mov    rdi,rax
  78b6cf:	call   0x4bab46
  78b6d4:	mov    rdx,QWORD PTR [rax]
  78b6d7:	add    rdx,0x38
  78b6db:	mov    rbx,QWORD PTR [rdx]
  78b6de:	mov    edx,DWORD PTR [rbp-0x30]
  78b6e1:	lea    esi,[rdx+0x1]
  78b6e4:	lea    rdx,[rbp-0x2f0]
  78b6eb:	mov    r9d,0x20
  78b6f1:	mov    r8,rdx
  78b6f4:	lea    rcx,[rip+0xc63a7c]        # 0x13ef177
  78b6fb:	mov    edx,0xa
  78b700:	mov    rdi,rax
  78b703:	call   rbx
  78b705:	lea    rax,[rbp-0x2f0]
  78b70c:	mov    rsi,rax
  78b70f:	mov    rax,QWORD PTR [rip+0x17012d2]        # 0x1e8c9e8
  78b716:	mov    rdi,rax
  78b719:	call   0x4b3a3a
  78b71e:	mov    DWORD PTR [rbp-0x354],eax
  78b724:	lea    rax,[rbp-0x2b0]
  78b72b:	mov    rdi,rax
  78b72e:	call   0x4bab46
  78b733:	mov    rdx,QWORD PTR [rax]
  78b736:	add    rdx,0x38
  78b73a:	mov    rbx,QWORD PTR [rdx]
  78b73d:	mov    edx,DWORD PTR [rbp-0x30]
  78b740:	lea    esi,[rdx+0x1]
  78b743:	lea    rdx,[rbp-0x2f0]
  78b74a:	mov    r9d,0x20
  78b750:	mov    r8,rdx
  78b753:	lea    rcx,[rip+0xc63a1d]        # 0x13ef177
  78b75a:	mov    edx,0xb
  78b75f:	mov    rdi,rax
  78b762:	call   rbx
  78b764:	lea    rax,[rbp-0x2f0]
  78b76b:	mov    rsi,rax
  78b76e:	mov    rax,QWORD PTR [rip+0x1701273]        # 0x1e8c9e8
  78b775:	mov    rdi,rax
  78b778:	call   0x4b3a3a
  78b77d:	mov    DWORD PTR [rbp-0x350],eax
  78b783:	lea    rax,[rbp-0x2b0]
  78b78a:	mov    rdi,rax
  78b78d:	call   0x4bab46
  78b792:	mov    rdx,QWORD PTR [rax]
  78b795:	add    rdx,0x50
  78b799:	mov    rbx,QWORD PTR [rdx]
  78b79c:	mov    edx,DWORD PTR [rbp-0x30]
  78b79f:	lea    esi,[rdx+0x1]
  78b7a2:	lea    rdx,[rbp-0x410]
  78b7a9:	add    rdx,0xc4
  78b7b0:	mov    r8,rdx
  78b7b3:	mov    ecx,0x0
  78b7b8:	mov    edx,0xc
  78b7bd:	mov    rdi,rax
  78b7c0:	call   rbx
  78b7c2:	lea    rax,[rbp-0x2b0]
  78b7c9:	mov    rdi,rax
  78b7cc:	call   0x4bab46
  78b7d1:	mov    rdx,QWORD PTR [rax]
  78b7d4:	add    rdx,0x50
  78b7d8:	mov    rbx,QWORD PTR [rdx]
  78b7db:	mov    edx,DWORD PTR [rbp-0x30]
  78b7de:	lea    esi,[rdx+0x1]
  78b7e1:	lea    rdx,[rbp-0x410]
  78b7e8:	add    rdx,0xc8
  78b7ef:	mov    r8,rdx
  78b7f2:	mov    ecx,0x0
  78b7f7:	mov    edx,0xd
  78b7fc:	mov    rdi,rax
  78b7ff:	call   rbx
  78b801:	lea    rax,[rbp-0x2b0]
  78b808:	mov    rdi,rax
  78b80b:	call   0x4bab46
  78b810:	mov    rdx,QWORD PTR [rax]
  78b813:	add    rdx,0x50
  78b817:	mov    rbx,QWORD PTR [rdx]
  78b81a:	mov    edx,DWORD PTR [rbp-0x30]
  78b81d:	lea    esi,[rdx+0x1]
  78b820:	lea    rdx,[rbp-0x410]
  78b827:	add    rdx,0xcc
  78b82e:	mov    r8,rdx
  78b831:	mov    ecx,0x0
  78b836:	mov    edx,0xe
  78b83b:	mov    rdi,rax
  78b83e:	call   rbx
  78b840:	lea    rax,[rbp-0x2b0]
  78b847:	mov    rdi,rax
  78b84a:	call   0x4bab46
  78b84f:	mov    rdx,QWORD PTR [rax]
  78b852:	add    rdx,0x50
  78b856:	mov    rbx,QWORD PTR [rdx]
  78b859:	mov    edx,DWORD PTR [rbp-0x30]
  78b85c:	lea    esi,[rdx+0x1]
  78b85f:	lea    rdx,[rbp-0x410]
  78b866:	add    rdx,0xd0
  78b86d:	mov    r8,rdx
  78b870:	mov    ecx,0x0
  78b875:	mov    edx,0xf
  78b87a:	mov    rdi,rax
  78b87d:	call   rbx
  78b87f:	lea    rax,[rbp-0x2b0]
  78b886:	mov    rdi,rax
  78b889:	call   0x4bab46
  78b88e:	mov    rdx,QWORD PTR [rax]
  78b891:	add    rdx,0x50
  78b895:	mov    rbx,QWORD PTR [rdx]
  78b898:	mov    edx,DWORD PTR [rbp-0x30]
  78b89b:	lea    esi,[rdx+0x1]
  78b89e:	lea    rdx,[rbp-0x410]
  78b8a5:	add    rdx,0xd4
  78b8ac:	mov    r8,rdx
  78b8af:	mov    ecx,0x0
  78b8b4:	mov    edx,0x10
  78b8b9:	mov    rdi,rax
  78b8bc:	call   rbx
  78b8be:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78b8c5:	cmp    al,0x1
  78b8c7:	jne    0x78b8de
  78b8c9:	mov    edx,DWORD PTR [rbp-0x33c]
  78b8cf:	mov    eax,edx
  78b8d1:	shl    eax,0x3
  78b8d4:	add    eax,edx
  78b8d6:	add    eax,eax
  78b8d8:	mov    DWORD PTR [rbp-0x33c],eax
  78b8de:	lea    rax,[rbp-0x2b0]
  78b8e5:	mov    rdi,rax
  78b8e8:	call   0x4bab46
  78b8ed:	mov    rdx,QWORD PTR [rax]
  78b8f0:	add    rdx,0x50
  78b8f4:	mov    rbx,QWORD PTR [rdx]
  78b8f7:	mov    edx,DWORD PTR [rbp-0x30]
  78b8fa:	lea    esi,[rdx+0x1]
  78b8fd:	lea    rdx,[rbp-0x410]
  78b904:	add    rdx,0xd8
  78b90b:	mov    r8,rdx
  78b90e:	mov    ecx,0x0
  78b913:	mov    edx,0x11
  78b918:	mov    rdi,rax
  78b91b:	call   rbx
  78b91d:	mov    eax,DWORD PTR [rbp-0x338]
  78b923:	sub    eax,0x1
  78b926:	mov    DWORD PTR [rbp-0x338],eax
  78b92c:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78b933:	test   al,al
  78b935:	jne    0x78b995
  78b937:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78b93e:	cmp    al,0x69
  78b940:	jne    0x78b995
  78b942:	mov    DWORD PTR [rbp-0x2c8],0x0
  78b94c:	lea    rax,[rbp-0x2b0]
  78b953:	mov    rdi,rax
  78b956:	call   0x4bab46
  78b95b:	mov    rdx,QWORD PTR [rax]
  78b95e:	add    rdx,0x50
  78b962:	mov    rbx,QWORD PTR [rdx]
  78b965:	mov    edx,DWORD PTR [rbp-0x30]
  78b968:	lea    esi,[rdx+0x1]
  78b96b:	lea    rdx,[rbp-0x2c8]
  78b972:	mov    r8,rdx
  78b975:	mov    ecx,0x0
  78b97a:	mov    edx,0x12
  78b97f:	mov    rdi,rax
  78b982:	call   rbx
  78b984:	mov    eax,DWORD PTR [rbp-0x2c8]
  78b98a:	mov    DWORD PTR [rbp-0x3bc],eax
  78b990:	jmp    0x78ba39
  78b995:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78b99c:	cmp    al,0x1
  78b99e:	jne    0x78b9e1
  78b9a0:	lea    rax,[rbp-0x2b0]
  78b9a7:	mov    rdi,rax
  78b9aa:	call   0x4bab46
  78b9af:	mov    rdx,QWORD PTR [rax]
  78b9b2:	add    rdx,0x50
  78b9b6:	mov    rbx,QWORD PTR [rdx]
  78b9b9:	mov    edx,DWORD PTR [rbp-0x30]
  78b9bc:	lea    esi,[rdx+0x1]
  78b9bf:	lea    rdx,[rbp-0x410]
  78b9c6:	add    rdx,0xdc
  78b9cd:	mov    r8,rdx
  78b9d0:	mov    ecx,0x0
  78b9d5:	mov    edx,0x12
  78b9da:	mov    rdi,rax
  78b9dd:	call   rbx
  78b9df:	jmp    0x78ba39
  78b9e1:	lea    rax,[rbp-0x2b0]
  78b9e8:	mov    rdi,rax
  78b9eb:	call   0x4bab46
  78b9f0:	mov    rdx,QWORD PTR [rax]
  78b9f3:	add    rdx,0x38
  78b9f7:	mov    rbx,QWORD PTR [rdx]
  78b9fa:	mov    edx,DWORD PTR [rbp-0x30]
  78b9fd:	lea    esi,[rdx+0x1]
  78ba00:	lea    rdx,[rbp-0x2f0]
  78ba07:	mov    r9d,0x20
  78ba0d:	mov    r8,rdx
  78ba10:	lea    rcx,[rip+0xc63760]        # 0x13ef177
  78ba17:	mov    edx,0x12
  78ba1c:	mov    rdi,rax
  78ba1f:	call   rbx
  78ba21:	movzx  eax,BYTE PTR [rbp-0x2f0]
  78ba28:	test   al,al
  78ba2a:	setne  al
  78ba2d:	movzx  eax,al
  78ba30:	mov    DWORD PTR [rbp-0x3bc],eax
  78ba36:	jmp    0x78ba39
  78ba38:	nop
  78ba39:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78ba40:	test   al,al
  78ba42:	jne    0x78bbfc
  78ba48:	mov    DWORD PTR [rbp-0x14],0xffffffff
  78ba4f:	lea    rax,[rbp-0x2b0]
  78ba56:	mov    rdi,rax
  78ba59:	call   0x4bab46
  78ba5e:	mov    rdx,QWORD PTR [rax]
  78ba61:	add    rdx,0x38
  78ba65:	mov    rbx,QWORD PTR [rdx]
  78ba68:	mov    edx,DWORD PTR [rbp-0x30]
  78ba6b:	lea    esi,[rdx+0x1]
  78ba6e:	lea    rdx,[rbp-0x2f0]
  78ba75:	mov    r9d,0x20
  78ba7b:	mov    r8,rdx
  78ba7e:	lea    rcx,[rip+0xc636f2]        # 0x13ef177
  78ba85:	mov    edx,0x16
  78ba8a:	mov    rdi,rax
  78ba8d:	call   rbx
  78ba8f:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78ba96:	cmp    al,0xe
  78ba98:	ja     0x78babf
  78ba9a:	lea    rax,[rbp-0x2f0]
  78baa1:	mov    rsi,rax
  78baa4:	mov    rax,QWORD PTR [rip+0x1701885]        # 0x1e8d330
  78baab:	lea    rdi,[rax+0x100]
  78bab2:	call   0xe11910
  78bab7:	mov    DWORD PTR [rbp-0x3c0],eax
  78babd:	jmp    0x78bb2e
  78babf:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78bac6:	cmp    al,0x64
  78bac8:	je     0x78bad5
  78baca:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78bad1:	cmp    al,0x6d
  78bad3:	jne    0x78bade
  78bad5:	mov    DWORD PTR [rbp-0x14],0x1
  78badc:	jmp    0x78bb2e
  78bade:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78bae5:	cmp    al,0x67
  78bae7:	je     0x78baf4
  78bae9:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78baf0:	cmp    al,0x6c
  78baf2:	jne    0x78bafd
  78baf4:	mov    DWORD PTR [rbp-0x14],0x0
  78bafb:	jmp    0x78bb2e
  78bafd:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78bb04:	cmp    al,0x65
  78bb06:	je     0x78bb13
  78bb08:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78bb0f:	cmp    al,0x6e
  78bb11:	jne    0x78bb1c
  78bb13:	mov    DWORD PTR [rbp-0x14],0x2
  78bb1a:	jmp    0x78bb2e
  78bb1c:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78bb23:	cmp    al,0x69
  78bb25:	jne    0x78bb2e
  78bb27:	mov    DWORD PTR [rbp-0x14],0x3
  78bb2e:	cmp    DWORD PTR [rbp-0x14],0xffffffff
  78bb32:	je     0x78bbfc
  78bb38:	mov    eax,DWORD PTR [rbp-0x14]
  78bb3b:	cdqe
  78bb3d:	mov    rdx,rax
  78bb40:	shl    rdx,0x4
  78bb44:	mov    rax,QWORD PTR [rip+0x17017e5]        # 0x1e8d330
  78bb4b:	add    rdx,rax
  78bb4e:	lea    rax,[rbp-0x2f0]
  78bb55:	mov    rsi,rax
  78bb58:	mov    rdi,rdx
  78bb5b:	call   0xe11910
  78bb60:	mov    DWORD PTR [rbp-0x3d0],eax
  78bb66:	mov    eax,DWORD PTR [rbp-0x14]
  78bb69:	cdqe
  78bb6b:	add    rax,0x4
  78bb6f:	mov    rdx,rax
  78bb72:	shl    rdx,0x4
  78bb76:	mov    rax,QWORD PTR [rip+0x17017b3]        # 0x1e8d330
  78bb7d:	add    rdx,rax
  78bb80:	lea    rax,[rbp-0x2f0]
  78bb87:	mov    rsi,rax
  78bb8a:	mov    rdi,rdx
  78bb8d:	call   0xe11910
  78bb92:	mov    DWORD PTR [rbp-0x3cc],eax
  78bb98:	mov    eax,DWORD PTR [rbp-0x14]
  78bb9b:	cdqe
  78bb9d:	add    rax,0xc
  78bba1:	mov    rdx,rax
  78bba4:	shl    rdx,0x4
  78bba8:	mov    rax,QWORD PTR [rip+0x1701781]        # 0x1e8d330
  78bbaf:	add    rdx,rax
  78bbb2:	lea    rax,[rbp-0x2f0]
  78bbb9:	mov    rsi,rax
  78bbbc:	mov    rdi,rdx
  78bbbf:	call   0xe11910
  78bbc4:	mov    DWORD PTR [rbp-0x3c8],eax
  78bbca:	mov    eax,DWORD PTR [rbp-0x14]
  78bbcd:	cdqe
  78bbcf:	add    rax,0x8
  78bbd3:	mov    rdx,rax
  78bbd6:	shl    rdx,0x4
  78bbda:	mov    rax,QWORD PTR [rip+0x170174f]        # 0x1e8d330
  78bbe1:	add    rdx,rax
  78bbe4:	lea    rax,[rbp-0x2f0]
  78bbeb:	mov    rsi,rax
  78bbee:	mov    rdi,rdx
  78bbf1:	call   0xe11910
  78bbf6:	mov    DWORD PTR [rbp-0x3c4],eax
  78bbfc:	lea    rax,[rbp-0x2b0]
  78bc03:	mov    rdi,rax
  78bc06:	call   0x4bab46
  78bc0b:	mov    rdx,QWORD PTR [rax]
  78bc0e:	add    rdx,0x38
  78bc12:	mov    rbx,QWORD PTR [rdx]
  78bc15:	mov    edx,DWORD PTR [rbp-0x30]
  78bc18:	lea    esi,[rdx+0x1]
  78bc1b:	lea    rdx,[rbp-0x410]
  78bc22:	add    rdx,0x20
  78bc26:	mov    r9d,0x20
  78bc2c:	mov    r8,rdx
  78bc2f:	lea    rcx,[rip+0xc63541]        # 0x13ef177
  78bc36:	mov    edx,0x17
  78bc3b:	mov    rdi,rax
  78bc3e:	call   rbx
  78bc40:	lea    rax,[rbp-0x2b0]
  78bc47:	mov    rdi,rax
  78bc4a:	call   0x4bab46
  78bc4f:	mov    rdx,QWORD PTR [rax]
  78bc52:	add    rdx,0x38
  78bc56:	mov    rbx,QWORD PTR [rdx]
  78bc59:	mov    edx,DWORD PTR [rbp-0x30]
  78bc5c:	lea    esi,[rdx+0x1]
  78bc5f:	lea    rdx,[rbp-0x410]
  78bc66:	add    rdx,0x58
  78bc6a:	mov    r9d,0x50
  78bc70:	mov    r8,rdx
  78bc73:	lea    rcx,[rip+0xc634fd]        # 0x13ef177
  78bc7a:	mov    edx,0x18
  78bc7f:	mov    rdi,rax
  78bc82:	call   rbx
  78bc84:	lea    rax,[rbp-0x2b0]
  78bc8b:	mov    rdi,rax
  78bc8e:	call   0x4bab46
  78bc93:	mov    rdx,QWORD PTR [rax]
  78bc96:	add    rdx,0x38
  78bc9a:	mov    rbx,QWORD PTR [rdx]
  78bc9d:	mov    edx,DWORD PTR [rbp-0x30]
  78bca0:	lea    esi,[rdx+0x1]
  78bca3:	lea    rdx,[rbp-0x2f0]
  78bcaa:	mov    r9d,0x20
  78bcb0:	mov    r8,rdx
  78bcb3:	lea    rcx,[rip+0xc634bd]        # 0x13ef177
  78bcba:	mov    edx,0x19
  78bcbf:	mov    rdi,rax
  78bcc2:	call   rbx
  78bcc4:	lea    rax,[rbp-0x2f0]
  78bccb:	mov    rsi,rax
  78bcce:	mov    rax,QWORD PTR [rip+0x1700d13]        # 0x1e8c9e8
  78bcd5:	mov    rdi,rax
  78bcd8:	call   0x4b3a3a
  78bcdd:	mov    DWORD PTR [rbp-0x24],eax
  78bce0:	mov    eax,DWORD PTR [rbp-0x24]
  78bce3:	and    eax,0xffff
  78bce8:	mov    DWORD PTR [rbp-0x32c],eax
  78bcee:	mov    eax,DWORD PTR [rbp-0x24]
  78bcf1:	shr    eax,0x10
  78bcf4:	mov    DWORD PTR [rbp-0x300],eax
  78bcfa:	mov    eax,DWORD PTR [rbp-0x300]
  78bd00:	test   eax,eax
  78bd02:	jle    0x78bd0c
  78bd04:	mov    eax,DWORD PTR [rbp-0x300]
  78bd0a:	jmp    0x78bd12
  78bd0c:	mov    eax,DWORD PTR [rbp-0x32c]
  78bd12:	mov    DWORD PTR [rbp-0x300],eax
  78bd18:	lea    rax,[rbp-0x2b0]
  78bd1f:	mov    rdi,rax
  78bd22:	call   0x4bab46
  78bd27:	mov    rdx,QWORD PTR [rax]
  78bd2a:	add    rdx,0x38
  78bd2e:	mov    rbx,QWORD PTR [rdx]
  78bd31:	mov    edx,DWORD PTR [rbp-0x30]
  78bd34:	lea    esi,[rdx+0x1]
  78bd37:	lea    rdx,[rbp-0x2f0]
  78bd3e:	mov    r9d,0x20
  78bd44:	mov    r8,rdx
  78bd47:	lea    rcx,[rip+0xc63429]        # 0x13ef177
  78bd4e:	mov    edx,0x1a
  78bd53:	mov    rdi,rax
  78bd56:	call   rbx
  78bd58:	lea    rax,[rbp-0x2f0]
  78bd5f:	mov    rsi,rax
  78bd62:	mov    rax,QWORD PTR [rip+0x1700c7f]        # 0x1e8c9e8
  78bd69:	mov    rdi,rax
  78bd6c:	call   0x4b3a3a
  78bd71:	mov    DWORD PTR [rbp-0x328],eax
  78bd77:	lea    rax,[rbp-0x2b0]
  78bd7e:	mov    rdi,rax
  78bd81:	call   0x4bab46
  78bd86:	mov    rdx,QWORD PTR [rax]
  78bd89:	add    rdx,0x50
  78bd8d:	mov    rbx,QWORD PTR [rdx]
  78bd90:	mov    edx,DWORD PTR [rbp-0x30]
  78bd93:	lea    esi,[rdx+0x1]
  78bd96:	lea    rdx,[rbp-0x410]
  78bd9d:	add    rdx,0xec
  78bda4:	mov    r8,rdx
  78bda7:	mov    ecx,0x0
  78bdac:	mov    edx,0x1b
  78bdb1:	mov    rdi,rax
  78bdb4:	call   rbx
  78bdb6:	lea    rax,[rbp-0x2b0]
  78bdbd:	mov    rdi,rax
  78bdc0:	call   0x4bab46
  78bdc5:	mov    rdx,QWORD PTR [rax]
  78bdc8:	add    rdx,0x50
  78bdcc:	mov    rbx,QWORD PTR [rdx]
  78bdcf:	mov    edx,DWORD PTR [rbp-0x30]
  78bdd2:	lea    esi,[rdx+0x1]
  78bdd5:	lea    rdx,[rbp-0x410]
  78bddc:	add    rdx,0xf0
  78bde3:	mov    r8,rdx
  78bde6:	mov    ecx,0x0
  78bdeb:	mov    edx,0x1c
  78bdf0:	mov    rdi,rax
  78bdf3:	call   rbx
  78bdf5:	lea    rax,[rbp-0x2b0]
  78bdfc:	mov    rdi,rax
  78bdff:	call   0x4bab46
  78be04:	mov    rdx,QWORD PTR [rax]
  78be07:	add    rdx,0x50
  78be0b:	mov    rbx,QWORD PTR [rdx]
  78be0e:	mov    edx,DWORD PTR [rbp-0x30]
  78be11:	lea    esi,[rdx+0x1]
  78be14:	lea    rdx,[rbp-0x410]
  78be1b:	add    rdx,0xf4
  78be22:	mov    r8,rdx
  78be25:	mov    ecx,0x0
  78be2a:	mov    edx,0x1d
  78be2f:	mov    rdi,rax
  78be32:	call   rbx
  78be34:	lea    rax,[rbp-0x2b0]
  78be3b:	mov    rdi,rax
  78be3e:	call   0x4bab46
  78be43:	mov    rdx,QWORD PTR [rax]
  78be46:	add    rdx,0x50
  78be4a:	mov    rbx,QWORD PTR [rdx]
  78be4d:	mov    edx,DWORD PTR [rbp-0x30]
  78be50:	lea    esi,[rdx+0x1]
  78be53:	lea    rdx,[rbp-0x410]
  78be5a:	add    rdx,0xfc
  78be61:	mov    r8,rdx
  78be64:	mov    ecx,0x0
  78be69:	mov    edx,0x1f
  78be6e:	mov    rdi,rax
  78be71:	call   rbx
  78be73:	lea    rax,[rbp-0x2b0]
  78be7a:	mov    rdi,rax
  78be7d:	call   0x4bab46
  78be82:	mov    rdx,QWORD PTR [rax]
  78be85:	add    rdx,0x50
  78be89:	mov    rbx,QWORD PTR [rdx]
  78be8c:	mov    edx,DWORD PTR [rbp-0x30]
  78be8f:	lea    esi,[rdx+0x1]
  78be92:	lea    rdx,[rbp-0x410]
  78be99:	add    rdx,0x100
  78bea0:	mov    r8,rdx
  78bea3:	mov    ecx,0x0
  78bea8:	mov    edx,0x20
  78bead:	mov    rdi,rax
  78beb0:	call   rbx
  78beb2:	lea    rax,[rbp-0x2b0]
  78beb9:	mov    rdi,rax
  78bebc:	call   0x4bab46
  78bec1:	mov    rdx,QWORD PTR [rax]
  78bec4:	add    rdx,0x50
  78bec8:	mov    rbx,QWORD PTR [rdx]
  78becb:	mov    edx,DWORD PTR [rbp-0x30]
  78bece:	lea    esi,[rdx+0x1]
  78bed1:	lea    rdx,[rbp-0x410]
  78bed8:	add    rdx,0x104
  78bedf:	mov    r8,rdx
  78bee2:	mov    ecx,0x0
  78bee7:	mov    edx,0x21
  78beec:	mov    rdi,rax
  78beef:	call   rbx
  78bef1:	lea    rax,[rbp-0x2b0]
  78bef8:	mov    rdi,rax
  78befb:	call   0x4bab46
  78bf00:	mov    rdx,QWORD PTR [rax]
  78bf03:	add    rdx,0x50
  78bf07:	mov    rbx,QWORD PTR [rdx]
  78bf0a:	mov    edx,DWORD PTR [rbp-0x30]
  78bf0d:	lea    esi,[rdx+0x1]
  78bf10:	lea    rdx,[rbp-0x410]
  78bf17:	add    rdx,0x108
  78bf1e:	mov    r8,rdx
  78bf21:	mov    ecx,0x0
  78bf26:	mov    edx,0x22
  78bf2b:	mov    rdi,rax
  78bf2e:	call   rbx
  78bf30:	mov    ecx,DWORD PTR [rbp-0x368]
  78bf36:	mov    edx,0x66666667
  78bf3b:	mov    eax,ecx
  78bf3d:	imul   edx
  78bf3f:	sar    edx,0x2
  78bf42:	mov    eax,ecx
  78bf44:	sar    eax,0x1f
  78bf47:	mov    ecx,edx
  78bf49:	sub    ecx,eax
  78bf4b:	mov    eax,ecx
  78bf4d:	add    eax,0x1
  78bf50:	mov    DWORD PTR [rbp-0x330],eax
  78bf56:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78bf5d:	test   al,al
  78bf5f:	jne    0x78bfa7
  78bf61:	mov    eax,DWORD PTR [rbp-0x344]
  78bf67:	test   eax,eax
  78bf69:	jle    0x78bfa7
  78bf6b:	movzx  eax,WORD PTR [rbp-0x2be]
  78bf72:	movzx  ebx,ax
  78bf75:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78bf7c:	movzx  ecx,al
  78bf7f:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78bf86:	movzx  edx,al
  78bf89:	mov    eax,DWORD PTR [rbp-0x344]
  78bf8f:	mov    r8d,ebx
  78bf92:	mov    esi,eax
  78bf94:	mov    rax,QWORD PTR [rip+0x170252d]        # 0x1e8e4c8
  78bf9b:	lea    rdi,[rax+0x12e1f8]
  78bfa2:	call   0x8ab3d0
  78bfa7:	mov    rax,QWORD PTR [rbp-0x418]
  78bfae:	mov    rdi,rax
  78bfb1:	call   0x79294c
  78bfb6:	mov    QWORD PTR [rbp-0x2a0],rax
  78bfbd:	mov    rax,QWORD PTR [rbp-0x418]
  78bfc4:	lea    rdx,[rbp-0x2c0]
  78bfcb:	mov    rsi,rdx
  78bfce:	mov    rdi,rax
  78bfd1:	call   0x792926
  78bfd6:	mov    QWORD PTR [rbp-0x290],rax
  78bfdd:	lea    rdx,[rbp-0x2a0]
  78bfe4:	lea    rax,[rbp-0x290]
  78bfeb:	mov    rsi,rdx
  78bfee:	mov    rdi,rax
  78bff1:	call   0x792966
  78bff6:	test   al,al
  78bff8:	je     0x78c03e
  78bffa:	mov    eax,DWORD PTR [rbp-0x30]
  78bffd:	lea    esi,[rax+0x1]
  78c000:	movzx  eax,WORD PTR [rbp-0x2be]
  78c007:	movzx  ecx,ax
  78c00a:	movzx  eax,BYTE PTR [rbp-0x2bf]
  78c011:	movzx  edx,al
  78c014:	movzx  eax,BYTE PTR [rbp-0x2c0]
  78c01b:	movzx  eax,al
  78c01e:	mov    rbx,QWORD PTR [rbp-0x420]
  78c025:	mov    r9,rbx
  78c028:	mov    r8d,esi
  78c02b:	mov    esi,eax
  78c02d:	lea    rdi,[rip+0xc6314c]        # 0x13ef180
  78c034:	mov    eax,0x0
  78c039:	call   0x44ae68
  78c03e:	lea    rdx,[rbp-0x410]
  78c045:	lea    rcx,[rbp-0x2c0]
  78c04c:	lea    rax,[rbp-0x150]
  78c053:	mov    rsi,rcx
  78c056:	mov    rdi,rax
  78c059:	call   0x792988
  78c05e:	lea    rdx,[rbp-0x150]
  78c065:	lea    rax,[rbp-0x270]
  78c06c:	mov    rsi,rdx
  78c06f:	mov    rdi,rax
  78c072:	call   0x792a30
  78c077:	mov    rax,QWORD PTR [rbp-0x418]
  78c07e:	lea    rdx,[rbp-0x270]
  78c085:	mov    rsi,rdx
  78c088:	mov    rdi,rax
  78c08b:	call   0x792ad6
  78c090:	mov    rcx,rax
  78c093:	mov    eax,edx
  78c095:	mov    QWORD PTR [rbp-0x430],rcx
  78c09c:	mov    DWORD PTR [rbp-0x428],eax
  78c0a2:	mov    rax,QWORD PTR [rbp-0x430]
  78c0a9:	mov    QWORD PTR [rbp-0x280],rax
  78c0b0:	movzx  eax,BYTE PTR [rbp-0x428]
  78c0b7:	mov    BYTE PTR [rbp-0x278],al
  78c0bd:	jmp    0x78c0c9
  78c0bf:	nop
  78c0c0:	jmp    0x78c0c9
  78c0c2:	nop
  78c0c3:	jmp    0x78c0c9
  78c0c5:	nop
  78c0c6:	jmp    0x78c0c9
  78c0c8:	nop
  78c0c9:	add    DWORD PTR [rbp-0x30],0x1
  78c0cd:	mov    eax,DWORD PTR [rbp-0x30]
  78c0d0:	cmp    eax,DWORD PTR [rbp-0x2c]
  78c0d3:	setl   al
  78c0d6:	test   al,al
  78c0d8:	jne    0x78a325
  78c0de:	jmp    0x78c102
  78c0e0:	mov    ebx,edx
  78c0e2:	mov    r12,rax
  78c0e5:	lea    rax,[rbp-0x2b0]
  78c0ec:	mov    rdi,rax
  78c0ef:	call   0x4bab14
  78c0f4:	mov    rax,r12
  78c0f7:	movsxd rdx,ebx
  78c0fa:	mov    rdi,rax
  78c0fd:	call   0x44b828
  78c102:	lea    rax,[rbp-0x2b0]
  78c109:	mov    rdi,rax
  78c10c:	call   0x4bab14
  78c111:	add    rsp,0x420
  78c118:	pop    rbx
  78c119:	pop    r12
  78c11b:	leave
  78c11c:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-7e61e2.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000007e61e2 <.data+0x3e61e2>:
  7e61e2:	push   rbp
  7e61e3:	mov    rbp,rsp
  7e61e6:	mov    QWORD PTR [rbp-0x8],rdi
  7e61ea:	mov    DWORD PTR [rbp-0xc],esi
  7e61ed:	cmp    DWORD PTR [rbp-0xc],0x0
  7e61f1:	js     0x7e61fc
  7e61f3:	cmp    DWORD PTR [rbp-0xc],0xffff
  7e61fa:	jle    0x7e6203
  7e61fc:	mov    eax,0x0
  7e6201:	jmp    0x7e6210
  7e6203:	mov    edx,DWORD PTR [rbp-0xc]
  7e6206:	mov    rax,QWORD PTR [rbp-0x8]
  7e620a:	movsxd rdx,edx
  7e620d:	mov    eax,DWORD PTR [rax+rdx*4]
  7e6210:	leave
  7e6211:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-7e6212.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000007e6212 <.data+0x3e6212>:
  7e6212:	push   rbp
  7e6213:	mov    rbp,rsp
  7e6216:	push   rbx
  7e6217:	sub    rsp,0x268
  7e621e:	mov    QWORD PTR [rbp-0x248],rdi
  7e6225:	mov    DWORD PTR [rbp-0x24c],esi
  7e622b:	mov    DWORD PTR [rbp-0x250],edx
  7e6231:	mov    DWORD PTR [rbp-0x254],ecx
  7e6237:	mov    DWORD PTR [rbp-0x258],r8d
  7e623e:	mov    DWORD PTR [rbp-0x28],0x0
  7e6245:	cmp    DWORD PTR [rbp-0x24c],0x0
  7e624c:	js     0x7e625a
  7e624e:	cmp    DWORD PTR [rbp-0x24c],0xffff
  7e6258:	jle    0x7e6262
  7e625a:	mov    eax,DWORD PTR [rbp-0x28]
  7e625d:	jmp    0x7e64f4
  7e6262:	mov    edx,DWORD PTR [rbp-0x24c]
  7e6268:	mov    rax,QWORD PTR [rbp-0x248]
  7e626f:	movsxd rdx,edx
  7e6272:	mov    eax,DWORD PTR [rax+rdx*4]
  7e6275:	mov    DWORD PTR [rbp-0x24],eax
  7e6278:	call   0x7e6cd4
  7e627d:	mov    edx,DWORD PTR [rbp-0x24c]
  7e6283:	mov    esi,edx
  7e6285:	mov    rdi,rax
  7e6288:	call   0x7ed06c
  7e628d:	cmp    eax,DWORD PTR [rbp-0x258]
  7e6293:	setne  al
  7e6296:	test   al,al
  7e6298:	je     0x7e6329
  7e629e:	call   0x7e6cd4
  7e62a3:	mov    edx,DWORD PTR [rbp-0x24c]
  7e62a9:	mov    esi,edx
  7e62ab:	mov    rdi,rax
  7e62ae:	call   0x7ed06c
  7e62b3:	mov    edi,DWORD PTR [rbp-0x258]
  7e62b9:	mov    esi,DWORD PTR [rbp-0x254]
  7e62bf:	mov    ecx,DWORD PTR [rbp-0x250]
  7e62c5:	mov    edx,DWORD PTR [rbp-0x24c]
  7e62cb:	lea    rbx,[rbp-0x240]
  7e62d2:	mov    DWORD PTR [rsp],eax
  7e62d5:	mov    r9d,edi
  7e62d8:	mov    r8d,esi
  7e62db:	lea    rsi,[rip+0xc1b91e]        # 0x1401c00
  7e62e2:	mov    rdi,rbx
  7e62e5:	mov    eax,0x0
  7e62ea:	call   0x44bfb8
  7e62ef:	lea    rax,[rbp-0x240]
  7e62f6:	mov    rsi,rax
  7e62f9:	mov    edi,0x3
  7e62fe:	mov    eax,0x0
  7e6303:	call   0xf6029c
  7e6308:	lea    rax,[rbp-0x240]
  7e630f:	mov    rsi,rax
  7e6312:	mov    edi,0x1
  7e6317:	mov    eax,0x0
  7e631c:	call   0x8d5b38
  7e6321:	mov    eax,DWORD PTR [rbp-0x28]
  7e6324:	jmp    0x7e64f4
  7e6329:	mov    edx,DWORD PTR [rbp-0x24c]
  7e632f:	mov    rax,QWORD PTR [rbp-0x248]
  7e6336:	movsxd rdx,edx
  7e6339:	mov    ecx,DWORD PTR [rbp-0x250]
  7e633f:	mov    DWORD PTR [rax+rdx*4],ecx
  7e6342:	mov    rax,QWORD PTR [rbp-0x248]
  7e6349:	mov    rax,QWORD PTR [rax+0x40808]
  7e6350:	test   rax,rax
  7e6353:	je     0x7e640e
  7e6359:	mov    DWORD PTR [rbp-0x20],0x0
  7e6360:	jmp    0x7e63ff
  7e6365:	mov    rax,QWORD PTR [rbp-0x248]
  7e636c:	mov    rax,QWORD PTR [rax+0x40808]
  7e6373:	lea    rdx,[rax+0x3a8]
  7e637a:	mov    eax,DWORD PTR [rbp-0x20]
  7e637d:	mov    esi,eax
  7e637f:	mov    rdi,rdx
  7e6382:	call   0x76997c
  7e6387:	mov    DWORD PTR [rbp-0x1c],eax
  7e638a:	cmp    DWORD PTR [rbp-0x1c],0x0
  7e638e:	jle    0x7e63f7
  7e6390:	mov    rax,QWORD PTR [rip+0x16a8131]        # 0x1e8e4c8
  7e6397:	mov    rax,QWORD PTR [rax+0x12a9f8]
  7e639e:	mov    edx,DWORD PTR [rbp-0x1c]
  7e63a1:	mov    esi,edx
  7e63a3:	mov    rdi,rax
  7e63a6:	call   0x4f3e80
  7e63ab:	mov    QWORD PTR [rbp-0x18],rax
  7e63af:	cmp    QWORD PTR [rbp-0x18],0x0
  7e63b4:	je     0x7e63fa
  7e63b6:	mov    edx,DWORD PTR [rbp-0x24c]
  7e63bc:	mov    rax,QWORD PTR [rbp-0x248]
  7e63c3:	movsxd rdx,edx
  7e63c6:	mov    ebx,DWORD PTR [rax+rdx*4]
  7e63c9:	mov    rax,QWORD PTR [rbp-0x18]
  7e63cd:	mov    rdi,rax
  7e63d0:	call   0x4f246c
  7e63d5:	mov    ecx,DWORD PTR [rbp-0x24]
  7e63d8:	mov    edx,DWORD PTR [rbp-0x24c]
  7e63de:	mov    r8d,ecx
  7e63e1:	mov    ecx,ebx
  7e63e3:	mov    esi,0x20001
  7e63e8:	mov    rdi,rax
  7e63eb:	mov    eax,0x0
  7e63f0:	call   0xd85c6a
  7e63f5:	jmp    0x7e63fb
  7e63f7:	nop
  7e63f8:	jmp    0x7e63fb
  7e63fa:	nop
  7e63fb:	add    DWORD PTR [rbp-0x20],0x1
  7e63ff:	cmp    DWORD PTR [rbp-0x20],0x23
  7e6403:	setle  al
  7e6406:	test   al,al
  7e6408:	jne    0x7e6365
  7e640e:	cmp    DWORD PTR [rbp-0x254],0x0
  7e6415:	je     0x7e646e
  7e6417:	mov    eax,DWORD PTR [rbp-0x24]
  7e641a:	cmp    eax,DWORD PTR [rbp-0x250]
  7e6420:	je     0x7e646e
  7e6422:	mov    rax,QWORD PTR [rbp-0x248]
  7e6429:	mov    rax,QWORD PTR [rax+0x40808]
  7e6430:	mov    rbx,rax
  7e6433:	call   0xd6d65a
  7e6438:	mov    esi,DWORD PTR [rbp-0x24]
  7e643b:	mov    ecx,DWORD PTR [rbp-0x24c]
  7e6441:	mov    edx,DWORD PTR [rbp-0x250]
  7e6447:	mov    DWORD PTR [rsp],edx
  7e644a:	mov    r9d,esi
  7e644d:	mov    r8d,ecx
  7e6450:	lea    rcx,[rip+0xc1b811]        # 0x1401c68
  7e6457:	lea    rdx,[rip+0xc1b828]        # 0x1401c86
  7e645e:	mov    rsi,rbx
  7e6461:	mov    rdi,rax
  7e6464:	mov    eax,0x0
  7e6469:	call   0xd6d774
  7e646e:	mov    rax,QWORD PTR [rbp-0x248]
  7e6475:	mov    rax,QWORD PTR [rax+0x40808]
  7e647c:	test   rax,rax
  7e647f:	je     0x7e64ea
  7e6481:	mov    rax,QWORD PTR [rbp-0x248]
  7e6488:	mov    rax,QWORD PTR [rax+0x40808]
  7e648f:	mov    eax,DWORD PTR [rax+0x2fc]
  7e6495:	test   eax,eax
  7e6497:	js     0x7e64ea
  7e6499:	cmp    DWORD PTR [rbp-0x254],0x0
  7e64a0:	je     0x7e64ea
  7e64a2:	mov    BYTE PTR [rbp-0x40],0x50
  7e64a6:	mov    eax,DWORD PTR [rbp-0x24c]
  7e64ac:	mov    DWORD PTR [rbp-0x3f],eax
  7e64af:	mov    eax,DWORD PTR [rbp-0x250]
  7e64b5:	mov    DWORD PTR [rbp-0x3b],eax
  7e64b8:	mov    rax,QWORD PTR [rip+0x16a8009]        # 0x1e8e4c8
  7e64bf:	mov    rax,QWORD PTR [rax+0x130b20]
  7e64c6:	mov    rdx,QWORD PTR [rbp-0x248]
  7e64cd:	mov    rdx,QWORD PTR [rdx+0x40808]
  7e64d4:	mov    ecx,DWORD PTR [rdx+0x2fc]
  7e64da:	lea    rbx,[rbp-0x40]
  7e64de:	mov    edx,0x9
  7e64e3:	mov    rsi,rbx
  7e64e6:	mov    edi,ecx
  7e64e8:	call   rax
  7e64ea:	mov    DWORD PTR [rbp-0x28],0x1
  7e64f1:	mov    eax,DWORD PTR [rbp-0x28]
  7e64f4:	add    rsp,0x268
  7e64fb:	pop    rbx
  7e64fc:	leave
  7e64fd:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-7e692e.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000007e692e <.data+0x3e692e>:
  7e692e:	push   rbp
  7e692f:	mov    rbp,rsp
  7e6932:	push   rbx
  7e6933:	sub    rsp,0x258
  7e693a:	mov    QWORD PTR [rbp-0x238],rdi
  7e6941:	mov    rax,QWORD PTR [rbp-0x238]
  7e6948:	mov    esi,0xb87
  7e694d:	mov    rdi,rax
  7e6950:	call   0x7e61e2
  7e6955:	mov    DWORD PTR [rbp-0x24],eax
  7e6958:	cmp    DWORD PTR [rbp-0x24],0xd
  7e695c:	je     0x7e6c34
  7e6962:	lea    rbx,[rbp-0xb0]
  7e6969:	mov    eax,0x0
  7e696e:	mov    edx,0x10
  7e6973:	mov    rdi,rbx
  7e6976:	mov    rcx,rdx
  7e6979:	rep stos QWORD PTR es:[rdi],rax
  7e697c:	lea    rbx,[rbp-0x130]
  7e6983:	mov    eax,0x0
  7e6988:	mov    edx,0x10
  7e698d:	mov    rdi,rbx
  7e6990:	mov    rcx,rdx
  7e6993:	rep stos QWORD PTR es:[rdi],rax
  7e6996:	mov    rax,QWORD PTR [rbp-0x238]
  7e699d:	mov    rax,QWORD PTR [rax+0x40808]
  7e69a4:	test   rax,rax
  7e69a7:	je     0x7e6a23
  7e69a9:	mov    rax,QWORD PTR [rbp-0x238]
  7e69b0:	mov    rax,QWORD PTR [rax+0x40808]
  7e69b7:	lea    rcx,[rax+0x380]
  7e69be:	lea    rax,[rbp-0xb0]
  7e69c5:	mov    edx,0x80
  7e69ca:	mov    rsi,rcx
  7e69cd:	mov    rdi,rax
  7e69d0:	call   0x44b008
  7e69d5:	mov    BYTE PTR [rbp-0x31],0x0
  7e69d9:	mov    rax,QWORD PTR [rbp-0x238]
  7e69e0:	mov    rax,QWORD PTR [rax+0x40808]
  7e69e7:	mov    rdi,rax
  7e69ea:	call   0x4e3452
  7e69ef:	mov    QWORD PTR [rbp-0x20],rax
  7e69f3:	cmp    QWORD PTR [rbp-0x20],0x0
  7e69f8:	je     0x7e6a23
  7e69fa:	mov    rax,QWORD PTR [rbp-0x20]
  7e69fe:	lea    rcx,[rax+0xac]
  7e6a05:	lea    rax,[rbp-0x130]
  7e6a0c:	mov    edx,0x80
  7e6a11:	mov    rsi,rcx
  7e6a14:	mov    rdi,rax
  7e6a17:	call   0x44b008
  7e6a1c:	mov    BYTE PTR [rbp-0xb1],0x0
  7e6a23:	mov    DWORD PTR [rbp-0x18],0x0
  7e6a2a:	jmp    0x7e6bf7
  7e6a2f:	cmp    DWORD PTR [rbp-0x18],0xb87
  7e6a36:	je     0x7e6bf2
  7e6a3c:	call   0x7e6cd4
  7e6a41:	mov    edx,DWORD PTR [rbp-0x18]
  7e6a44:	mov    esi,edx
  7e6a46:	mov    rdi,rax
  7e6a49:	call   0x7e7044
  7e6a4e:	mov    DWORD PTR [rbp-0x14],eax
  7e6a51:	cmp    DWORD PTR [rbp-0x14],0x0
  7e6a55:	jle    0x7e6bf3
  7e6a5b:	cmp    DWORD PTR [rbp-0x14],0xd
  7e6a5f:	jg     0x7e6b8d
  7e6a65:	mov    eax,DWORD PTR [rbp-0x24]
  7e6a68:	cmp    eax,DWORD PTR [rbp-0x14]
  7e6a6b:	jl     0x7e6a77
  7e6a6d:	cmp    DWORD PTR [rbp-0x24],0xd
  7e6a71:	jle    0x7e6bf3
  7e6a77:	mov    eax,DWORD PTR [rbp-0x24]
  7e6a7a:	cmp    eax,DWORD PTR [rbp-0x14]
  7e6a7d:	jge    0x7e6ad9
  7e6a7f:	mov    edx,DWORD PTR [rbp-0x18]
  7e6a82:	mov    rax,QWORD PTR [rbp-0x238]
  7e6a89:	movsxd rdx,edx
  7e6a8c:	mov    ecx,DWORD PTR [rax+rdx*4]
  7e6a8f:	mov    esi,DWORD PTR [rbp-0x24]
  7e6a92:	mov    ebx,DWORD PTR [rbp-0x18]
  7e6a95:	lea    rdx,[rbp-0x130]
  7e6a9c:	lea    rax,[rbp-0xb0]
  7e6aa3:	mov    DWORD PTR [rsp+0x10],ecx
  7e6aa7:	mov    ecx,DWORD PTR [rbp-0x14]
  7e6aaa:	mov    DWORD PTR [rsp+0x8],ecx
  7e6aae:	mov    DWORD PTR [rsp],0xd
  7e6ab5:	mov    r9d,esi
  7e6ab8:	mov    r8d,ebx
  7e6abb:	mov    rcx,rdx
  7e6abe:	mov    rdx,rax
  7e6ac1:	lea    rsi,[rip+0xc1b1c8]        # 0x1401c90
  7e6ac8:	mov    edi,0x6
  7e6acd:	mov    eax,0x0
  7e6ad2:	call   0xf6029c
  7e6ad7:	jmp    0x7e6b31
  7e6ad9:	mov    edx,DWORD PTR [rbp-0x18]
  7e6adc:	mov    rax,QWORD PTR [rbp-0x238]
  7e6ae3:	movsxd rdx,edx
  7e6ae6:	mov    ecx,DWORD PTR [rax+rdx*4]
  7e6ae9:	mov    esi,DWORD PTR [rbp-0x24]
  7e6aec:	mov    ebx,DWORD PTR [rbp-0x18]
  7e6aef:	lea    rdx,[rbp-0x130]
  7e6af6:	lea    rax,[rbp-0xb0]
  7e6afd:	mov    DWORD PTR [rsp+0x10],ecx
  7e6b01:	mov    ecx,DWORD PTR [rbp-0x14]
  7e6b04:	mov    DWORD PTR [rsp+0x8],ecx
  7e6b08:	mov    DWORD PTR [rsp],0xd
  7e6b0f:	mov    r9d,esi
  7e6b12:	mov    r8d,ebx
  7e6b15:	mov    rcx,rdx
  7e6b18:	mov    rdx,rax
  7e6b1b:	lea    rsi,[rip+0xc1b1f6]        # 0x1401d18
  7e6b22:	mov    edi,0x6
  7e6b27:	mov    eax,0x0
  7e6b2c:	call   0xf6029c
  7e6b31:	mov    rax,QWORD PTR [rbp-0x238]
  7e6b38:	mov    rax,QWORD PTR [rax+0x40808]
  7e6b3f:	mov    rbx,rax
  7e6b42:	call   0xd6d65a
  7e6b47:	mov    ecx,DWORD PTR [rbp-0x18]
  7e6b4a:	mov    edx,DWORD PTR [rbp-0x24]
  7e6b4d:	mov    DWORD PTR [rsp],edx
  7e6b50:	mov    r9d,0xd
  7e6b56:	mov    r8d,ecx
  7e6b59:	lea    rcx,[rip+0xc1b238]        # 0x1401d98
  7e6b60:	lea    rdx,[rip+0xc1b11f]        # 0x1401c86
  7e6b67:	mov    rsi,rbx
  7e6b6a:	mov    rdi,rax
  7e6b6d:	mov    eax,0x0
  7e6b72:	call   0xd6d774
  7e6b77:	mov    edx,DWORD PTR [rbp-0x18]
  7e6b7a:	mov    rax,QWORD PTR [rbp-0x238]
  7e6b81:	movsxd rdx,edx
  7e6b84:	mov    DWORD PTR [rax+rdx*4],0x0
  7e6b8b:	jmp    0x7e6bf3
  7e6b8d:	mov    eax,DWORD PTR [rip+0x16afc45]        # 0x1e967d8
  7e6b93:	test   eax,eax
  7e6b95:	jle    0x7e6bf3
  7e6b97:	mov    eax,DWORD PTR [rip+0x16afc3b]        # 0x1e967d8
  7e6b9d:	sub    eax,0x1
  7e6ba0:	mov    DWORD PTR [rip+0x16afc32],eax        # 0x1e967d8
  7e6ba6:	mov    ecx,DWORD PTR [rbp-0x14]
  7e6ba9:	mov    edx,DWORD PTR [rbp-0x18]
  7e6bac:	lea    rax,[rbp-0x230]
  7e6bb3:	mov    r9d,0xd
  7e6bb9:	mov    r8d,ecx
  7e6bbc:	mov    ecx,edx
  7e6bbe:	lea    rdx,[rip+0xc1b1f3]        # 0x1401db8
  7e6bc5:	mov    esi,0x100
  7e6bca:	mov    rdi,rax
  7e6bcd:	mov    eax,0x0
  7e6bd2:	call   0x44b588
  7e6bd7:	lea    rax,[rbp-0x230]
  7e6bde:	mov    rsi,rax
  7e6be1:	mov    edi,0x1000006
  7e6be6:	mov    eax,0x0
  7e6beb:	call   0xf6029c
  7e6bf0:	jmp    0x7e6bf3
  7e6bf2:	nop
  7e6bf3:	add    DWORD PTR [rbp-0x18],0x1
  7e6bf7:	cmp    DWORD PTR [rbp-0x18],0xffff
  7e6bfe:	setle  al
  7e6c01:	test   al,al
  7e6c03:	jne    0x7e6a2f
  7e6c09:	mov    rax,QWORD PTR [rbp-0x238]
  7e6c10:	mov    r8d,0x2000d1c
  7e6c16:	mov    ecx,0x1
  7e6c1b:	mov    edx,0xd
  7e6c20:	mov    esi,0xb87
  7e6c25:	mov    rdi,rax
  7e6c28:	call   0x7e6212
  7e6c2d:	mov    eax,0x1
  7e6c32:	jmp    0x7e6c39
  7e6c34:	mov    eax,0x0
  7e6c39:	add    rsp,0x258
  7e6c40:	pop    rbx
  7e6c41:	leave
  7e6c42:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-7e6cd4.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000007e6cd4 <.data+0x3e6cd4>:
  7e6cd4:	push   rbp
  7e6cd5:	mov    rbp,rsp
  7e6cd8:	push   r13
  7e6cda:	push   r12
  7e6cdc:	push   rbx
  7e6cdd:	sub    rsp,0x8
  7e6ce1:	lea    rax,[rip+0x23063d8]        # 0x2aed0c0
  7e6ce8:	movzx  eax,BYTE PTR [rax]
  7e6ceb:	test   al,al
  7e6ced:	jne    0x7e6d64
  7e6cef:	lea    rdi,[rip+0x23063ca]        # 0x2aed0c0
  7e6cf6:	call   0x44b2f8
  7e6cfb:	test   eax,eax
  7e6cfd:	setne  al
  7e6d00:	test   al,al
  7e6d02:	je     0x7e6d64
  7e6d04:	mov    ebx,0x0
  7e6d09:	lea    rdi,[rip+0x23063d0]        # 0x2aed0e0
  7e6d10:	call   0x7e6d76
  7e6d15:	lea    rdi,[rip+0x23063a4]        # 0x2aed0c0
  7e6d1c:	call   0x44b648
  7e6d21:	mov    rax,QWORD PTR [rip+0x16a4720]        # 0x1e8b448
  7e6d28:	mov    rdx,QWORD PTR [rip+0x16a6959]        # 0x1e8d688
  7e6d2f:	lea    rsi,[rip+0x23063aa]        # 0x2aed0e0
  7e6d36:	mov    rdi,rax
  7e6d39:	call   0x44bcf8
  7e6d3e:	jmp    0x7e6d64
  7e6d40:	mov    r12d,edx
  7e6d43:	mov    r13,rax
  7e6d46:	test   bl,bl
  7e6d48:	jne    0x7e6d56
  7e6d4a:	lea    rdi,[rip+0x230636f]        # 0x2aed0c0
  7e6d51:	call   0x44b418
  7e6d56:	mov    rax,r13
  7e6d59:	movsxd rdx,r12d
  7e6d5c:	mov    rdi,rax
  7e6d5f:	call   0x44b828
  7e6d64:	lea    rax,[rip+0x2306375]        # 0x2aed0e0
  7e6d6b:	add    rsp,0x8
  7e6d6f:	pop    rbx
  7e6d70:	pop    r12
  7e6d72:	pop    r13
  7e6d74:	leave
  7e6d75:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-7e6da4.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000007e6da4 <.data+0x3e6da4>:
  7e6da4:	push   rbp
  7e6da5:	mov    rbp,rsp
  7e6da8:	push   r12
  7e6daa:	push   rbx
  7e6dab:	sub    rsp,0x70
  7e6daf:	mov    QWORD PTR [rbp-0x78],rdi
  7e6db3:	mov    rax,QWORD PTR [rbp-0x78]
  7e6db7:	mov    rdi,rax
  7e6dba:	call   0x7e70b4
  7e6dbf:	lea    rax,[rbp-0x40]
  7e6dc3:	mov    rdi,rax
  7e6dc6:	call   0x4baafe
  7e6dcb:	mov    DWORD PTR [rbp-0x2c],0x0
  7e6dd2:	mov    edx,0x0
  7e6dd7:	mov    esi,0x0
  7e6ddc:	lea    rdi,[rip+0xc1b035]        # 0x1401e18
  7e6de3:	call   0xf5a0d4
  7e6de8:	mov    rdx,rax
  7e6deb:	lea    rax,[rbp-0x40]
  7e6def:	mov    rsi,rdx
  7e6df2:	mov    rdi,rax
  7e6df5:	call   0x4baace
  7e6dfa:	lea    rax,[rbp-0x40]
  7e6dfe:	mov    rdi,rax
  7e6e01:	call   0x4bab2e
  7e6e06:	test   al,al
  7e6e08:	je     0x7e7003
  7e6e0e:	lea    rax,[rbp-0x40]
  7e6e12:	mov    rdi,rax
  7e6e15:	call   0x4bab46
  7e6e1a:	mov    rdx,QWORD PTR [rax]
  7e6e1d:	add    rdx,0x28
  7e6e21:	mov    rdx,QWORD PTR [rdx]
  7e6e24:	mov    rdi,rax
  7e6e27:	call   rdx
  7e6e29:	mov    DWORD PTR [rbp-0x20],eax
  7e6e2c:	mov    DWORD PTR [rbp-0x1c],0x3
  7e6e33:	jmp    0x7e6ff2
  7e6e38:	mov    DWORD PTR [rbp-0x44],0x0
  7e6e3f:	lea    rax,[rbp-0x40]
  7e6e43:	mov    rdi,rax
  7e6e46:	call   0x4bab46
  7e6e4b:	mov    rdx,QWORD PTR [rax]
  7e6e4e:	add    rdx,0x48
  7e6e52:	mov    rbx,QWORD PTR [rdx]
  7e6e55:	lea    rdx,[rbp-0x44]
  7e6e59:	mov    esi,DWORD PTR [rbp-0x1c]
  7e6e5c:	mov    r9d,0x1
  7e6e62:	mov    r8,rdx
  7e6e65:	mov    ecx,0x0
  7e6e6a:	lea    rdx,[rip+0xc1afca]        # 0x1401e3b
  7e6e71:	mov    rdi,rax
  7e6e74:	call   rbx
  7e6e76:	mov    eax,DWORD PTR [rbp-0x44]
  7e6e79:	test   eax,eax
  7e6e7b:	js     0x7e6fee
  7e6e81:	mov    eax,DWORD PTR [rbp-0x44]
  7e6e84:	cmp    eax,0xffff
  7e6e89:	ja     0x7e6fee
  7e6e8f:	mov    eax,DWORD PTR [rbp-0x44]
  7e6e92:	cdqe
  7e6e94:	shl    rax,0x3
  7e6e98:	add    rax,QWORD PTR [rbp-0x78]
  7e6e9c:	mov    QWORD PTR [rbp-0x18],rax
  7e6ea0:	mov    DWORD PTR [rbp-0x48],0x0
  7e6ea7:	lea    rax,[rbp-0x40]
  7e6eab:	mov    rdi,rax
  7e6eae:	call   0x4bab46
  7e6eb3:	mov    rdx,QWORD PTR [rax]
  7e6eb6:	add    rdx,0x48
  7e6eba:	mov    rbx,QWORD PTR [rdx]
  7e6ebd:	lea    rdx,[rbp-0x48]
  7e6ec1:	mov    esi,DWORD PTR [rbp-0x1c]
  7e6ec4:	mov    r9d,0x1
  7e6eca:	mov    r8,rdx
  7e6ecd:	mov    ecx,0x0
  7e6ed2:	lea    rdx,[rip+0xc1af69]        # 0x1401e42
  7e6ed9:	mov    rdi,rax
  7e6edc:	call   rbx
  7e6ede:	mov    eax,DWORD PTR [rbp-0x48]
  7e6ee1:	shl    eax,0x5
  7e6ee4:	sar    eax,0x5
  7e6ee7:	mov    rdx,QWORD PTR [rbp-0x18]
  7e6eeb:	mov    ecx,eax
  7e6eed:	and    ecx,0x7ffffff
  7e6ef3:	mov    eax,DWORD PTR [rdx+0x4]
  7e6ef6:	and    eax,0xf8000000
  7e6efb:	or     eax,ecx
  7e6efd:	mov    DWORD PTR [rdx+0x4],eax
  7e6f00:	lea    rax,[rbp-0x40]
  7e6f04:	mov    rdi,rax
  7e6f07:	call   0x4bab46
  7e6f0c:	mov    rdx,QWORD PTR [rax]
  7e6f0f:	add    rdx,0x48
  7e6f13:	mov    rbx,QWORD PTR [rdx]
  7e6f16:	lea    rdx,[rbp-0x48]
  7e6f1a:	mov    esi,DWORD PTR [rbp-0x1c]
  7e6f1d:	mov    r9d,0x1
  7e6f23:	mov    r8,rdx
  7e6f26:	mov    ecx,0x0
  7e6f2b:	lea    rdx,[rip+0xc1af1f]        # 0x1401e51
  7e6f32:	mov    rdi,rax
  7e6f35:	call   rbx
  7e6f37:	mov    edx,DWORD PTR [rbp-0x48]
  7e6f3a:	mov    rax,QWORD PTR [rbp-0x18]
  7e6f3e:	mov    DWORD PTR [rax],edx
  7e6f40:	lea    rax,[rbp-0x40]
  7e6f44:	mov    rdi,rax
  7e6f47:	call   0x4bab46
  7e6f4c:	mov    rdx,QWORD PTR [rax]
  7e6f4f:	add    rdx,0x48
  7e6f53:	mov    rbx,QWORD PTR [rdx]
  7e6f56:	lea    rdx,[rbp-0x48]
  7e6f5a:	mov    esi,DWORD PTR [rbp-0x1c]
  7e6f5d:	mov    r9d,0x1
  7e6f63:	mov    r8,rdx
  7e6f66:	mov    ecx,0x0
  7e6f6b:	lea    rdx,[rip+0xc1aeea]        # 0x1401e5c
  7e6f72:	mov    rdi,rax
  7e6f75:	call   rbx
  7e6f77:	lea    rax,[rbp-0x40]
  7e6f7b:	mov    rdi,rax
  7e6f7e:	call   0x4bab46
  7e6f83:	mov    rdx,QWORD PTR [rax]
  7e6f86:	add    rdx,0x48
  7e6f8a:	mov    rbx,QWORD PTR [rdx]
  7e6f8d:	lea    rdx,[rbp-0x48]
  7e6f91:	mov    esi,DWORD PTR [rbp-0x1c]
  7e6f94:	mov    r9d,0x1
  7e6f9a:	mov    r8,rdx
  7e6f9d:	mov    ecx,0x0
  7e6fa2:	lea    rdx,[rip+0xc1aec0]        # 0x1401e69
  7e6fa9:	mov    rdi,rax
  7e6fac:	call   rbx
  7e6fae:	mov    eax,DWORD PTR [rbp-0x48]
  7e6fb1:	shl    eax,0x4
  7e6fb4:	sar    al,0x4
  7e6fb7:	mov    rdx,QWORD PTR [rbp-0x18]
  7e6fbb:	and    eax,0xf
  7e6fbe:	lea    ecx,[rax*8+0x0]
  7e6fc5:	movzx  eax,BYTE PTR [rdx+0x7]
  7e6fc9:	and    eax,0xffffff87
  7e6fcc:	or     eax,ecx
  7e6fce:	mov    BYTE PTR [rdx+0x7],al
  7e6fd1:	mov    eax,DWORD PTR [rbp-0x48]
  7e6fd4:	test   eax,eax
  7e6fd6:	setne  dl
  7e6fd9:	mov    rax,QWORD PTR [rbp-0x18]
  7e6fdd:	mov    ecx,edx
  7e6fdf:	shl    ecx,0x7
  7e6fe2:	movzx  edx,BYTE PTR [rax+0x7]
  7e6fe6:	and    edx,0x7f
  7e6fe9:	or     edx,ecx
  7e6feb:	mov    BYTE PTR [rax+0x7],dl
  7e6fee:	add    DWORD PTR [rbp-0x1c],0x1
  7e6ff2:	mov    eax,DWORD PTR [rbp-0x1c]
  7e6ff5:	cmp    eax,DWORD PTR [rbp-0x20]
  7e6ff8:	setle  al
  7e6ffb:	test   al,al
  7e6ffd:	jne    0x7e6e38
  7e7003:	cmp    DWORD PTR [rbp-0x2c],0x0
  7e7007:	setne  al
  7e700a:	movzx  ebx,al
  7e700d:	lea    rax,[rbp-0x40]
  7e7011:	mov    rdi,rax
  7e7014:	call   0x4bab14
  7e7019:	mov    eax,ebx
  7e701b:	add    rsp,0x70
  7e701f:	pop    rbx
  7e7020:	pop    r12
  7e7022:	leave
  7e7023:	ret
  7e7024:	mov    ebx,edx
  7e7026:	mov    r12,rax
  7e7029:	lea    rax,[rbp-0x40]
  7e702d:	mov    rdi,rax
  7e7030:	call   0x4bab14
  7e7035:	mov    rax,r12
  7e7038:	movsxd rdx,ebx
  7e703b:	mov    rdi,rax
  7e703e:	call   0x44b828


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-7ed06c.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000007ed06c <.data+0x3ed06c>:
  7ed06c:	push   rbp
  7ed06d:	mov    rbp,rsp
  7ed070:	mov    QWORD PTR [rbp-0x8],rdi
  7ed074:	mov    DWORD PTR [rbp-0xc],esi
  7ed077:	mov    edx,DWORD PTR [rbp-0xc]
  7ed07a:	mov    rax,QWORD PTR [rbp-0x8]
  7ed07e:	movsxd rdx,edx
  7ed081:	mov    eax,DWORD PTR [rax+rdx*8]
  7ed084:	leave
  7ed085:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-9918a8.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000009918a8 <.data+0x5918a8>:
  9918a8:	push   rbp
  9918a9:	mov    rbp,rsp
  9918ac:	sub    rsp,0x10
  9918b0:	mov    QWORD PTR [rbp-0x8],rdi
  9918b4:	call   0xe7f3e8
  9918b9:	mov    edx,eax
  9918bb:	mov    rax,QWORD PTR [rbp-0x8]
  9918bf:	mov    rcx,QWORD PTR [rip+0x14fa072]        # 0x1e8b938
  9918c6:	mov    rsi,rcx
  9918c9:	mov    rdi,rax
  9918cc:	call   0xf680ee
  9918d1:	call   0x9a4eb2
  9918d6:	mov    edx,eax
  9918d8:	mov    rax,QWORD PTR [rbp-0x8]
  9918dc:	mov    rcx,QWORD PTR [rip+0x14fb6bd]        # 0x1e8cfa0
  9918e3:	mov    rsi,rcx
  9918e6:	mov    rdi,rax
  9918e9:	call   0xf680ee
  9918ee:	call   0x9ad6bb
  9918f3:	mov    edx,eax
  9918f5:	mov    rax,QWORD PTR [rbp-0x8]
  9918f9:	mov    rcx,QWORD PTR [rip+0x14f8260]        # 0x1e89b60
  991900:	mov    rsi,rcx
  991903:	mov    rdi,rax
  991906:	call   0xf680ee
  99190b:	call   0x9df4e1
  991910:	mov    edx,eax
  991912:	mov    rax,QWORD PTR [rbp-0x8]
  991916:	mov    rcx,QWORD PTR [rip+0x14fc81b]        # 0x1e8e138
  99191d:	mov    rsi,rcx
  991920:	mov    rdi,rax
  991923:	call   0xf680ee
  991928:	mov    rax,QWORD PTR [rip+0x14f8521]        # 0x1e89e50
  99192f:	mov    edx,DWORD PTR [rax]
  991931:	mov    rax,QWORD PTR [rbp-0x8]
  991935:	mov    rcx,QWORD PTR [rip+0x14f8794]        # 0x1e8a0d0
  99193c:	mov    rsi,rcx
  99193f:	mov    rdi,rax
  991942:	call   0xf680ee
  991947:	mov    rax,QWORD PTR [rip+0x14f8c9a]        # 0x1e8a5e8
  99194e:	mov    edx,DWORD PTR [rax]
  991950:	mov    rax,QWORD PTR [rbp-0x8]
  991954:	mov    rcx,QWORD PTR [rip+0x14f9e5d]        # 0x1e8b7b8
  99195b:	mov    rsi,rcx
  99195e:	mov    rdi,rax
  991961:	call   0xf680ee
  991966:	leave
  991967:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-999968.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000999968 <.data+0x599968>:
  999968:	push   rbp
  999969:	mov    rbp,rsp
  99996c:	push   rbx
  99996d:	sub    rsp,0x1e8
  999974:	mov    QWORD PTR [rbp-0x1e8],rdi
  99997b:	mov    DWORD PTR [rbp-0x44],0x0
  999982:	mov    QWORD PTR [rbp-0x40],0x0
  99998a:	mov    QWORD PTR [rbp-0x38],0x0
  999992:	mov    DWORD PTR [rbp-0x2c],0x0
  999999:	mov    DWORD PTR [rbp-0x48],0x0
  9999a0:	mov    QWORD PTR [rbp-0x1e0],0x0
  9999ab:	lea    rbx,[rbp-0x1d8]
  9999b2:	mov    eax,0x0
  9999b7:	mov    edx,0x1f
  9999bc:	mov    rdi,rbx
  9999bf:	mov    rcx,rdx
  9999c2:	rep stos QWORD PTR es:[rdi],rax
  9999c5:	lea    rax,[rbp-0xe0]
  9999cc:	mov    rdi,rax
  9999cf:	call   0x9aad96
  9999d4:	mov    rax,QWORD PTR [rbp-0x1e8]
  9999db:	mov    rdi,rax
  9999de:	call   0xf84cf7
  9999e3:	mov    DWORD PTR [rbp-0x28],eax
  9999e6:	mov    eax,DWORD PTR [rbp-0x28]
  9999e9:	cmp    eax,0xf
  9999ec:	ja     0x9999f4
  9999ee:	cmp    DWORD PTR [rbp-0x28],0x3
  9999f2:	jg     0x999a25
  9999f4:	mov    eax,DWORD PTR [rbp-0x28]
  9999f7:	mov    ecx,0xf
  9999fc:	mov    edx,eax
  9999fe:	lea    rsi,[rip+0xac22ef]        # 0x145bcf4
  999a05:	mov    edi,0x3
  999a0a:	mov    eax,0x0
  999a0f:	call   0xf6029c
  999a14:	cmp    DWORD PTR [rbp-0x28],0x3
  999a18:	jle    0x999c83
  999a1e:	mov    DWORD PTR [rbp-0x28],0xf
  999a25:	lea    rax,[rbp-0x90]
  999a2c:	mov    edx,0x3c
  999a31:	mov    esi,0x0
  999a36:	mov    rdi,rax
  999a39:	call   0x44b268
  999a3e:	mov    DWORD PTR [rbp-0x80],0x1
  999a45:	mov    DWORD PTR [rbp-0x24],0x0
  999a4c:	jmp    0x999a7a
  999a4e:	mov    ebx,DWORD PTR [rbp-0x24]
  999a51:	mov    eax,DWORD PTR [rbp-0x24]
  999a54:	lea    edx,[rax+0x1]
  999a57:	mov    rax,QWORD PTR [rbp-0x1e8]
  999a5e:	mov    esi,edx
  999a60:	mov    rdi,rax
  999a63:	call   0xf8569a
  999a68:	cvttsd2si edx,xmm0
  999a6c:	movsxd rax,ebx
  999a6f:	mov    DWORD PTR [rbp+rax*4-0x90],edx
  999a76:	add    DWORD PTR [rbp-0x24],0x1
  999a7a:	mov    eax,DWORD PTR [rbp-0x24]
  999a7d:	cmp    eax,DWORD PTR [rbp-0x28]
  999a80:	setl   al
  999a83:	test   al,al
  999a85:	jne    0x999a4e
  999a87:	lea    rax,[rbp-0xe0]
  999a8e:	mov    edx,0x44
  999a93:	mov    esi,0x0
  999a98:	mov    rdi,rax
  999a9b:	call   0x44b268
  999aa0:	mov    eax,DWORD PTR [rbp-0x90]
  999aa6:	mov    DWORD PTR [rbp-0xe0],eax
  999aac:	mov    eax,DWORD PTR [rbp-0x8c]
  999ab2:	mov    DWORD PTR [rbp-0xdc],eax
  999ab8:	mov    eax,DWORD PTR [rbp-0x88]
  999abe:	mov    DWORD PTR [rbp-0xd8],eax
  999ac4:	mov    eax,DWORD PTR [rbp-0x84]
  999aca:	mov    DWORD PTR [rbp-0xd4],eax
  999ad0:	mov    eax,DWORD PTR [rbp-0x80]
  999ad3:	mov    DWORD PTR [rbp-0xd0],eax
  999ad9:	mov    eax,DWORD PTR [rbp-0x7c]
  999adc:	mov    DWORD PTR [rbp-0xc0],eax
  999ae2:	mov    eax,DWORD PTR [rbp-0x78]
  999ae5:	mov    DWORD PTR [rbp-0xcc],eax
  999aeb:	mov    eax,DWORD PTR [rbp-0x74]
  999aee:	mov    DWORD PTR [rbp-0xbc],eax
  999af4:	mov    eax,DWORD PTR [rbp-0x70]
  999af7:	mov    DWORD PTR [rbp-0xc8],eax
  999afd:	mov    eax,DWORD PTR [rbp-0x6c]
  999b00:	mov    DWORD PTR [rbp-0xb8],eax
  999b06:	mov    eax,DWORD PTR [rbp-0x68]
  999b09:	mov    DWORD PTR [rbp-0xc4],eax
  999b0f:	mov    eax,DWORD PTR [rbp-0x64]
  999b12:	mov    DWORD PTR [rbp-0xb4],eax
  999b18:	mov    eax,DWORD PTR [rbp-0x60]
  999b1b:	mov    DWORD PTR [rbp-0xb0],eax
  999b21:	mov    eax,DWORD PTR [rbp-0x5c]
  999b24:	mov    DWORD PTR [rbp-0xac],eax
  999b2a:	mov    eax,DWORD PTR [rbp-0x58]
  999b2d:	mov    DWORD PTR [rbp-0xa8],eax
  999b33:	mov    rax,QWORD PTR [rbp-0x1e8]
  999b3a:	lea    rsi,[rip+0xac21d1]        # 0x145bd12
  999b41:	mov    rdi,rax
  999b44:	call   0xf85da0
  999b49:	mov    rax,QWORD PTR [rbp-0x1e8]
  999b50:	mov    rdi,rax
  999b53:	call   0xf84cf7
  999b58:	mov    edx,eax
  999b5a:	mov    rax,QWORD PTR [rbp-0x1e8]
  999b61:	mov    esi,edx
  999b63:	mov    rdi,rax
  999b66:	call   0xf856fa
  999b6b:	mov    QWORD PTR [rbp-0x20],rax
  999b6f:	mov    rax,QWORD PTR [rbp-0x1e8]
  999b76:	lea    rsi,[rip+0xac21a6]        # 0x145bd23
  999b7d:	mov    rdi,rax
  999b80:	call   0xf85da0
  999b85:	mov    rax,QWORD PTR [rbp-0x1e8]
  999b8c:	mov    rdi,rax
  999b8f:	call   0xf84cf7
  999b94:	mov    edx,eax
  999b96:	mov    rax,QWORD PTR [rbp-0x1e8]
  999b9d:	mov    esi,edx
  999b9f:	mov    rdi,rax
  999ba2:	call   0xf856fa
  999ba7:	mov    QWORD PTR [rbp-0x18],rax
  999bab:	cmp    QWORD PTR [rbp-0x18],0x0
  999bb0:	je     0x999bc3
  999bb2:	mov    rax,QWORD PTR [rbp-0x18]
  999bb6:	movzx  eax,BYTE PTR [rax]
  999bb9:	test   al,al
  999bbb:	je     0x999bc3
  999bbd:	mov    rdx,QWORD PTR [rbp-0x18]
  999bc1:	jmp    0x999bca
  999bc3:	lea    rdx,[rip+0xac216c]        # 0x145bd36
  999bca:	cmp    QWORD PTR [rbp-0x20],0x0
  999bcf:	je     0x999be2
  999bd1:	mov    rax,QWORD PTR [rbp-0x20]
  999bd5:	movzx  eax,BYTE PTR [rax]
  999bd8:	test   al,al
  999bda:	je     0x999be2
  999bdc:	mov    rax,QWORD PTR [rbp-0x20]
  999be0:	jmp    0x999be9
  999be2:	lea    rax,[rip+0xac2154]        # 0x145bd3d
  999be9:	lea    rbx,[rbp-0x1e0]
  999bf0:	mov    r8,rdx
  999bf3:	mov    rcx,rax
  999bf6:	lea    rdx,[rip+0xac2149]        # 0x145bd46
  999bfd:	mov    esi,0x100
  999c02:	mov    rdi,rbx
  999c05:	mov    eax,0x0
  999c0a:	call   0x44b588
  999c0f:	mov    BYTE PTR [rbp-0xe1],0x0
  999c16:	mov    rax,QWORD PTR [rbp-0x1e8]
  999c1d:	mov    rdi,rax
  999c20:	call   0xe3526a
  999c25:	mov    DWORD PTR [rbp-0x44],eax
  999c28:	cmp    DWORD PTR [rbp-0x44],0x0
  999c2c:	jle    0x999c84
  999c2e:	cmp    DWORD PTR [rbp-0x44],0x707
  999c35:	jg     0x999c84
  999c37:	mov    rax,QWORD PTR [rip+0x14f488a]        # 0x1e8e4c8
  999c3e:	mov    rax,QWORD PTR [rax+0x12a9e0]
  999c45:	mov    edx,DWORD PTR [rbp-0x44]
  999c48:	mov    esi,edx
  999c4a:	mov    rdi,rax
  999c4d:	call   0x4d4f3c
  999c52:	mov    QWORD PTR [rbp-0x40],rax
  999c56:	cmp    QWORD PTR [rbp-0x40],0x0
  999c5b:	je     0x999c84
  999c5d:	lea    rcx,[rbp-0x48]
  999c61:	lea    rdx,[rbp-0x1e0]
  999c68:	lea    rbx,[rbp-0xe0]
  999c6f:	mov    rax,QWORD PTR [rbp-0x40]
  999c73:	mov    rsi,rbx
  999c76:	mov    rdi,rax
  999c79:	call   0x4ead6e
  999c7e:	mov    DWORD PTR [rbp-0x2c],eax
  999c81:	jmp    0x999c84
  999c83:	nop
  999c84:	cvtsi2sd xmm0,DWORD PTR [rbp-0x2c]
  999c89:	mov    rax,QWORD PTR [rbp-0x1e8]
  999c90:	mov    rdi,rax
  999c93:	call   0xf85a04
  999c98:	mov    eax,DWORD PTR [rbp-0x48]
  999c9b:	cvtsi2sd xmm0,eax
  999c9f:	mov    rax,QWORD PTR [rbp-0x1e8]
  999ca6:	mov    rdi,rax
  999ca9:	call   0xf85a04
  999cae:	mov    eax,0x2
  999cb3:	add    rsp,0x1e8
  999cba:	pop    rbx
  999cbb:	leave
  999cbc:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-9aad96.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

00000000009aad96 <.data+0x5aad96>:
  9aad96:	push   rbp
  9aad97:	mov    rbp,rsp
  9aad9a:	sub    rsp,0x20
  9aad9e:	mov    QWORD PTR [rbp-0x18],rdi
  9aada2:	mov    rax,QWORD PTR [rbp-0x18]
  9aada6:	mov    edx,0x44
  9aadab:	mov    esi,0x0
  9aadb0:	mov    rdi,rax
  9aadb3:	call   0x44b268
  9aadb8:	mov    DWORD PTR [rbp-0x4],0x0
  9aadbf:	jmp    0x9aadf0
  9aadc1:	mov    edx,DWORD PTR [rbp-0x4]
  9aadc4:	mov    rax,QWORD PTR [rbp-0x18]
  9aadc8:	movsxd rdx,edx
  9aadcb:	add    rdx,0x4
  9aadcf:	mov    DWORD PTR [rax+rdx*4+0x4],0xffffffff
  9aadd7:	mov    edx,DWORD PTR [rbp-0x4]
  9aadda:	mov    rax,QWORD PTR [rbp-0x18]
  9aadde:	movsxd rdx,edx
  9aade1:	add    rdx,0x8
  9aade5:	mov    DWORD PTR [rax+rdx*4],0xffffffff
  9aadec:	add    DWORD PTR [rbp-0x4],0x1
  9aadf0:	cmp    DWORD PTR [rbp-0x4],0x2
  9aadf4:	setle  al
  9aadf7:	test   al,al
  9aadf9:	jne    0x9aadc1
  9aadfb:	leave
  9aadfc:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-e3b51d.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000e3b51d <.data+0xa3b51d>:
  e3b51d:	push   rbp
  e3b51e:	mov    rbp,rsp
  e3b521:	sub    rsp,0x30
  e3b525:	mov    QWORD PTR [rbp-0x28],rdi
  e3b529:	mov    rax,QWORD PTR [rbp-0x28]
  e3b52d:	mov    rdi,rax
  e3b530:	call   0xf84cf7
  e3b535:	mov    DWORD PTR [rbp-0x18],eax
  e3b538:	cmp    DWORD PTR [rbp-0x18],0x0
  e3b53c:	jg     0xe3b554
  e3b53e:	mov    rax,QWORD PTR [rbp-0x28]
  e3b542:	mov    rdi,rax
  e3b545:	call   0xf859b2
  e3b54a:	mov    eax,0x1
  e3b54f:	jmp    0xe3b609
  e3b554:	cmp    DWORD PTR [rbp-0x18],0x1
  e3b558:	jle    0xe3b571
  e3b55a:	mov    rax,QWORD PTR [rbp-0x28]
  e3b55e:	mov    esi,0x2
  e3b563:	mov    rdi,rax
  e3b566:	call   0xf8569a
  e3b56b:	cvttsd2si eax,xmm0
  e3b56f:	jmp    0xe3b57d
  e3b571:	mov    rax,QWORD PTR [rbp-0x28]
  e3b575:	mov    rdi,rax
  e3b578:	call   0xe3526a
  e3b57d:	mov    DWORD PTR [rbp-0x14],eax
  e3b580:	cmp    DWORD PTR [rbp-0x14],0x0
  e3b584:	jle    0xe3b5f8
  e3b586:	mov    rax,QWORD PTR [rip+0x1052f3b]        # 0x1e8e4c8
  e3b58d:	mov    rax,QWORD PTR [rax+0x12a9e0]
  e3b594:	mov    edx,DWORD PTR [rbp-0x14]
  e3b597:	mov    esi,edx
  e3b599:	mov    rdi,rax
  e3b59c:	call   0x4d4f3c
  e3b5a1:	mov    QWORD PTR [rbp-0x10],rax
  e3b5a5:	cmp    QWORD PTR [rbp-0x10],0x0
  e3b5aa:	jne    0xe3b5bf
  e3b5ac:	mov    rax,QWORD PTR [rbp-0x28]
  e3b5b0:	mov    rdi,rax
  e3b5b3:	call   0xf859b2
  e3b5b8:	mov    eax,0x1
  e3b5bd:	jmp    0xe3b609
  e3b5bf:	mov    rax,QWORD PTR [rbp-0x28]
  e3b5c3:	mov    esi,0x1
  e3b5c8:	mov    rdi,rax
  e3b5cb:	call   0xf8569a
  e3b5d0:	cvttsd2si edx,xmm0
  e3b5d4:	mov    rax,QWORD PTR [rbp-0x10]
  e3b5d8:	mov    esi,edx
  e3b5da:	mov    rdi,rax
  e3b5dd:	call   0x4e76b6
  e3b5e2:	mov    DWORD PTR [rbp-0x4],eax
  e3b5e5:	cvtsi2sd xmm0,DWORD PTR [rbp-0x4]
  e3b5ea:	mov    rax,QWORD PTR [rbp-0x28]
  e3b5ee:	mov    rdi,rax
  e3b5f1:	call   0xf85a04
  e3b5f6:	jmp    0xe3b604
  e3b5f8:	mov    rax,QWORD PTR [rbp-0x28]
  e3b5fc:	mov    rdi,rax
  e3b5ff:	call   0xf859b2
  e3b604:	mov    eax,0x1
  e3b609:	leave
  e3b60a:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-e3b60b.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000e3b60b <.data+0xa3b60b>:
  e3b60b:	push   rbp
  e3b60c:	mov    rbp,rsp
  e3b60f:	push   rbx
  e3b610:	sub    rsp,0x78
  e3b614:	mov    QWORD PTR [rbp-0x58],rdi
  e3b618:	mov    rax,QWORD PTR [rbp-0x58]
  e3b61c:	mov    rdi,rax
  e3b61f:	call   0xf84cf7
  e3b624:	mov    DWORD PTR [rbp-0x4c],eax
  e3b627:	cmp    DWORD PTR [rbp-0x4c],0x1
  e3b62b:	jg     0xe3b637
  e3b62d:	mov    eax,0x0
  e3b632:	jmp    0xe3b834
  e3b637:	cmp    DWORD PTR [rbp-0x4c],0x3
  e3b63b:	jle    0xe3b654
  e3b63d:	mov    rax,QWORD PTR [rbp-0x58]
  e3b641:	mov    esi,0x4
  e3b646:	mov    rdi,rax
  e3b649:	call   0xf8569a
  e3b64e:	cvttsd2si eax,xmm0
  e3b652:	jmp    0xe3b660
  e3b654:	mov    rax,QWORD PTR [rbp-0x58]
  e3b658:	mov    rdi,rax
  e3b65b:	call   0xe3526a
  e3b660:	mov    DWORD PTR [rbp-0x48],eax
  e3b663:	mov    rax,QWORD PTR [rbp-0x58]
  e3b667:	mov    esi,0x1
  e3b66c:	mov    rdi,rax
  e3b66f:	call   0xf8569a
  e3b674:	cvttsd2si eax,xmm0
  e3b678:	mov    DWORD PTR [rbp-0x44],eax
  e3b67b:	mov    rax,QWORD PTR [rbp-0x58]
  e3b67f:	mov    esi,0x2
  e3b684:	mov    rdi,rax
  e3b687:	call   0xf8569a
  e3b68c:	cvttsd2si eax,xmm0
  e3b690:	mov    DWORD PTR [rbp-0x40],eax
  e3b693:	mov    DWORD PTR [rbp-0x3c],0x0
  e3b69a:	cmp    DWORD PTR [rbp-0x4c],0x2
  e3b69e:	jle    0xe3b6b8
  e3b6a0:	mov    rax,QWORD PTR [rbp-0x58]
  e3b6a4:	mov    esi,0x3
  e3b6a9:	mov    rdi,rax
  e3b6ac:	call   0xf8569a
  e3b6b1:	cvttsd2si eax,xmm0
  e3b6b5:	mov    DWORD PTR [rbp-0x3c],eax
  e3b6b8:	cmp    DWORD PTR [rbp-0x48],0x0
  e3b6bc:	jg     0xe3b6c8
  e3b6be:	mov    eax,0x0
  e3b6c3:	jmp    0xe3b834
  e3b6c8:	mov    rax,QWORD PTR [rip+0x1052df9]        # 0x1e8e4c8
  e3b6cf:	mov    rax,QWORD PTR [rax+0x12a9e0]
  e3b6d6:	mov    edx,DWORD PTR [rbp-0x48]
  e3b6d9:	mov    esi,edx
  e3b6db:	mov    rdi,rax
  e3b6de:	call   0x4d4f3c
  e3b6e3:	mov    QWORD PTR [rbp-0x38],rax
  e3b6e7:	cmp    QWORD PTR [rbp-0x38],0x0
  e3b6ec:	jne    0xe3b6f8
  e3b6ee:	mov    eax,0x0
  e3b6f3:	jmp    0xe3b834
  e3b6f8:	mov    ecx,DWORD PTR [rbp-0x3c]
  e3b6fb:	mov    edx,DWORD PTR [rbp-0x40]
  e3b6fe:	mov    ebx,DWORD PTR [rbp-0x44]
  e3b701:	mov    rax,QWORD PTR [rbp-0x38]
  e3b705:	mov    r8d,ecx
  e3b708:	mov    ecx,0x1
  e3b70d:	mov    esi,ebx
  e3b70f:	mov    rdi,rax
  e3b712:	call   0x4e76e0
  e3b717:	mov    DWORD PTR [rbp-0x2c],eax
  e3b71a:	cmp    DWORD PTR [rbp-0x2c],0x0
  e3b71e:	jne    0xe3b82f
  e3b724:	mov    rax,QWORD PTR [rbp-0x38]
  e3b728:	mov    rdi,rax
  e3b72b:	call   0x4e3452
  e3b730:	mov    QWORD PTR [rbp-0x28],rax
  e3b734:	cmp    QWORD PTR [rbp-0x28],0x0
  e3b739:	je     0xe3b82f
  e3b73f:	mov    rax,QWORD PTR [rbp-0x58]
  e3b743:	lea    rsi,[rip+0x70f1bf]        # 0x154a909
  e3b74a:	mov    rdi,rax
  e3b74d:	call   0xf85da0
  e3b752:	mov    rax,QWORD PTR [rbp-0x58]
  e3b756:	mov    rdi,rax
  e3b759:	call   0xf84cf7
  e3b75e:	mov    edx,eax
  e3b760:	mov    rax,QWORD PTR [rbp-0x58]
  e3b764:	mov    esi,edx
  e3b766:	mov    rdi,rax
  e3b769:	call   0xf856fa
  e3b76e:	mov    QWORD PTR [rbp-0x20],rax
  e3b772:	mov    rax,QWORD PTR [rbp-0x58]
  e3b776:	lea    rsi,[rip+0x70f19d]        # 0x154a91a
  e3b77d:	mov    rdi,rax
  e3b780:	call   0xf85da0
  e3b785:	mov    rax,QWORD PTR [rbp-0x58]
  e3b789:	mov    rdi,rax
  e3b78c:	call   0xf84cf7
  e3b791:	mov    edx,eax
  e3b793:	mov    rax,QWORD PTR [rbp-0x58]
  e3b797:	mov    esi,edx
  e3b799:	mov    rdi,rax
  e3b79c:	call   0xf856fa
  e3b7a1:	mov    QWORD PTR [rbp-0x18],rax
  e3b7a5:	cmp    QWORD PTR [rbp-0x18],0x0
  e3b7aa:	je     0xe3b7bd
  e3b7ac:	mov    rax,QWORD PTR [rbp-0x18]
  e3b7b0:	movzx  eax,BYTE PTR [rax]
  e3b7b3:	test   al,al
  e3b7b5:	je     0xe3b7bd
  e3b7b7:	mov    rdx,QWORD PTR [rbp-0x18]
  e3b7bb:	jmp    0xe3b7c4
  e3b7bd:	lea    rdx,[rip+0x70f3e5]        # 0x154aba9
  e3b7c4:	cmp    QWORD PTR [rbp-0x20],0x0
  e3b7c9:	je     0xe3b7dc
  e3b7cb:	mov    rax,QWORD PTR [rbp-0x20]
  e3b7cf:	movzx  eax,BYTE PTR [rax]
  e3b7d2:	test   al,al
  e3b7d4:	je     0xe3b7dc
  e3b7d6:	mov    rax,QWORD PTR [rbp-0x20]
  e3b7da:	jmp    0xe3b7e3
  e3b7dc:	lea    rax,[rip+0x70f3d2]        # 0x154abb5
  e3b7e3:	mov    rcx,QWORD PTR [rbp-0x28]
  e3b7e7:	lea    rsi,[rcx+0xac]
  e3b7ee:	mov    rcx,QWORD PTR [rbp-0x38]
  e3b7f2:	lea    rbx,[rcx+0x380]
  e3b7f9:	mov    ecx,DWORD PTR [rbp-0x3c]
  e3b7fc:	mov    DWORD PTR [rsp+0x10],ecx
  e3b800:	mov    ecx,DWORD PTR [rbp-0x40]
  e3b803:	mov    DWORD PTR [rsp+0x8],ecx
  e3b807:	mov    ecx,DWORD PTR [rbp-0x44]
  e3b80a:	mov    DWORD PTR [rsp],ecx
  e3b80d:	mov    r9,rdx
  e3b810:	mov    r8,rax
  e3b813:	mov    rcx,rsi
  e3b816:	mov    rdx,rbx
  e3b819:	lea    rsi,[rip+0x70f3a0]        # 0x154abc0
  e3b820:	mov    edi,0x1000003
  e3b825:	mov    eax,0x0
  e3b82a:	call   0xf6029c
  e3b82f:	mov    eax,0x0
  e3b834:	add    rsp,0x78
  e3b838:	pop    rbx
  e3b839:	leave
  e3b83a:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-e5d566.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000e5d566 <.data+0xa5d566>:
  e5d566:	push   rbp
  e5d567:	mov    rbp,rsp
  e5d56a:	sub    rsp,0x20
  e5d56e:	mov    QWORD PTR [rbp-0x18],rdi
  e5d572:	mov    rax,QWORD PTR [rbp-0x18]
  e5d576:	mov    rdi,rax
  e5d579:	call   0xe3526a
  e5d57e:	mov    DWORD PTR [rbp-0xc],eax
  e5d581:	cmp    DWORD PTR [rbp-0xc],0x0
  e5d585:	jle    0xe5d5b9
  e5d587:	mov    rax,QWORD PTR [rip+0x1030f3a]        # 0x1e8e4c8
  e5d58e:	mov    rax,QWORD PTR [rax+0x12a9e0]
  e5d595:	mov    edx,DWORD PTR [rbp-0xc]
  e5d598:	mov    esi,edx
  e5d59a:	mov    rdi,rax
  e5d59d:	call   0x4d4f3c
  e5d5a2:	mov    QWORD PTR [rbp-0x8],rax
  e5d5a6:	cmp    QWORD PTR [rbp-0x8],0x0
  e5d5ab:	je     0xe5d5b9
  e5d5ad:	mov    rax,QWORD PTR [rbp-0x8]
  e5d5b1:	mov    rdi,rax
  e5d5b4:	call   0x4e709e
  e5d5b9:	mov    eax,0x0
  e5d5be:	leave
  e5d5bf:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-e7f3e8.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000e7f3e8 <.data+0xa7f3e8>:
  e7f3e8:	push   rbp
  e7f3e9:	mov    rbp,rsp
  e7f3ec:	mov    eax,0x3e4
  e7f3f1:	leave
  e7f3f2:	ret


# ARCHIVE ENTRY: gs-architecture-static-20261003/evidence/domains-f680ee.asm

gs-combat-static-20261003/derived/SO2GameSvrD.unpacked.elf:     file format binary


Disassembly of section .data:

0000000000f680ee <.data+0xb680ee>:
  f680ee:	push   rbp
  f680ef:	mov    rbp,rsp
  f680f2:	sub    rsp,0x30
  f680f6:	mov    QWORD PTR [rbp-0x18],rdi
  f680fa:	mov    QWORD PTR [rbp-0x20],rsi
  f680fe:	mov    DWORD PTR [rbp-0x24],edx
  f68101:	cmp    DWORD PTR [rbp-0x24],0x0
  f68105:	jle    0xf68113
  f68107:	mov    rax,QWORD PTR [rbp-0x18]
  f6810b:	mov    rax,QWORD PTR [rax]
  f6810e:	test   rax,rax
  f68111:	jne    0xf6811a
  f68113:	mov    eax,0x0
  f68118:	jmp    0xf68183
  f6811a:	mov    DWORD PTR [rbp-0x4],0x0
  f68121:	jmp    0xf68171
  f68123:	mov    eax,DWORD PTR [rbp-0x4]
  f68126:	cdqe
  f68128:	shl    rax,0x4
  f6812c:	add    rax,QWORD PTR [rbp-0x20]
  f68130:	mov    rcx,QWORD PTR [rax+0x8]
  f68134:	mov    rax,QWORD PTR [rbp-0x18]
  f68138:	mov    rax,QWORD PTR [rax]
  f6813b:	mov    edx,0x0
  f68140:	mov    rsi,rcx
  f68143:	mov    rdi,rax
  f68146:	call   0xf85b35
  f6814b:	mov    eax,DWORD PTR [rbp-0x4]
  f6814e:	cdqe
  f68150:	shl    rax,0x4
  f68154:	add    rax,QWORD PTR [rbp-0x20]
  f68158:	mov    rdx,QWORD PTR [rax]
  f6815b:	mov    rax,QWORD PTR [rbp-0x18]
  f6815f:	mov    rax,QWORD PTR [rax]
  f68162:	mov    rsi,rdx
  f68165:	mov    rdi,rax
  f68168:	call   0xf86223
  f6816d:	add    DWORD PTR [rbp-0x4],0x1
  f68171:	mov    eax,DWORD PTR [rbp-0x4]
  f68174:	cmp    eax,DWORD PTR [rbp-0x24]
  f68177:	setl   al
  f6817a:	test   al,al
  f6817c:	jne    0xf68123
  f6817e:	mov    eax,0x1
  f68183:	leave
  f68184:	ret

