
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006b1606:
  6b1606:	55                   	push   rbp
  6b1607:	48 89 e5             	mov    rbp,rsp
  6b160a:	53                   	push   rbx
  6b160b:	48 83 ec 38          	sub    rsp,0x38
  6b160f:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6b1613:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6b1616:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  6b1619:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  6b161c:	44 89 c0             	mov    eax,r8d
  6b161f:	88 45 c8             	mov    BYTE PTR [rbp-0x38],al
  6b1622:	80 7d c8 00          	cmp    BYTE PTR [rbp-0x38],0x0
  6b1626:	74 4d                	je     6b1675
  6b1628:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b162c:	8b 70 70             	mov    esi,DWORD PTR [rax+0x70]
  6b162f:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  6b1632:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6b1635:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  6b1638:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b163c:	41 89 f0             	mov    r8d,esi
  6b163f:	89 de                	mov    esi,ebx
  6b1641:	48 89 c7             	mov    rdi,rax
  6b1644:	e8 5d 3e fe ff       	call   6954a6
  6b1649:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6b164c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b1650:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  6b1653:	83 f8 ff             	cmp    eax,0xffffffff
  6b1656:	74 0c                	je     6b1664
  6b1658:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b165c:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  6b165f:	83 c0 01             	add    eax,0x1
  6b1662:	eb 05                	jmp    6b1669
  6b1664:	b8 01 00 00 00       	mov    eax,0x1
  6b1669:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6b166d:	89 42 70             	mov    DWORD PTR [rdx+0x70],eax
  6b1670:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6b1673:	eb 1d                	jmp    6b1692
  6b1675:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  6b1678:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6b167b:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  6b167e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b1682:	41 b8 00 00 00 00    	mov    r8d,0x0
  6b1688:	89 de                	mov    esi,ebx
  6b168a:	48 89 c7             	mov    rdi,rax
  6b168d:	e8 14 3e fe ff       	call   6954a6
  6b1692:	48 83 c4 38          	add    rsp,0x38
  6b1696:	5b                   	pop    rbx
  6b1697:	c9                   	leave
  6b1698:	c3                   	ret
