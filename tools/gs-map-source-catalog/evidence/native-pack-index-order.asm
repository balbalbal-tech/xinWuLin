
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5e7de <_ZN9KPackListD1Ev@@Base+0x86>:
  f5e7de:	55                   	push   rbp
  f5e7df:	48 89 e5             	mov    rbp,rsp
  f5e7e2:	48 83 ec 30          	sub    rsp,0x30
  f5e7e6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f5e7ea:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f5e7ed:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  f5e7f1:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f5e7f8:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f5e7ff:	eb 35                	jmp    f5e836 <_ZN9KPackListD1Ev@@Base+0xde>
  f5e801:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f5e804:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5e808:	48 63 d2             	movsxd rdx,edx
  f5e80b:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
  f5e80f:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f5e813:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  f5e816:	89 ce                	mov    esi,ecx
  f5e818:	48 89 c7             	mov    rdi,rax
  f5e81b:	e8 18 41 02 00       	call   f82938 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0xff4>
  f5e820:	85 c0                	test   eax,eax
  f5e822:	0f 95 c0             	setne  al
  f5e825:	84 c0                	test   al,al
  f5e827:	74 09                	je     f5e832 <_ZN9KPackListD1Ev@@Base+0xda>
  f5e829:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  f5e830:	eb 18                	jmp    f5e84a <_ZN9KPackListD1Ev@@Base+0xf2>
  f5e832:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f5e836:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5e83a:	8b 80 00 01 00 00    	mov    eax,DWORD PTR [rax+0x100]
  f5e840:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f5e843:	0f 9f c0             	setg   al
  f5e846:	84 c0                	test   al,al
  f5e848:	75 b7                	jne    f5e801 <_ZN9KPackListD1Ev@@Base+0xa9>
  f5e84a:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  f5e84d:	c9                   	leave
  f5e84e:	c3                   	ret
  f5e84f:	90                   	nop
