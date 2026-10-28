
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e275c4:
  e275c4:	55                   	push   rbp
  e275c5:	48 89 e5             	mov    rbp,rsp
  e275c8:	53                   	push   rbx
  e275c9:	48 83 ec 18          	sub    rsp,0x18
  e275cd:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e275d1:	89 f0                	mov    eax,esi
  e275d3:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  e275d6:	88 45 e4             	mov    BYTE PTR [rbp-0x1c],al
  e275d9:	80 7d e4 00          	cmp    BYTE PTR [rbp-0x1c],0x0
  e275dd:	74 46                	je     e27625
  e275df:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e275e3:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  e275e6:	48 8b 15 7b 69 06 01 	mov    rdx,QWORD PTR [rip+0x106697b]        # 1e8df68
  e275ed:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  e275f0:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  e275f4:	8b 52 3c             	mov    edx,DWORD PTR [rdx+0x3c]
  e275f7:	48 63 d2             	movsxd rdx,edx
  e275fa:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  e27601:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  e27605:	48 8d 5a 38          	lea    rbx,[rdx+0x38]
  e27609:	41 b8 00 00 00 00    	mov    r8d,0x0
  e2760f:	b9 00 00 00 00       	mov    ecx,0x0
  e27614:	89 c2                	mov    edx,eax
  e27616:	be a1 0f 00 00       	mov    esi,0xfa1
  e2761b:	48 89 df             	mov    rdi,rbx
  e2761e:	e8 d1 0f 8b ff       	call   6d85f4
  e27623:	eb 6e                	jmp    e27693
  e27625:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  e27629:	75 0e                	jne    e27639
  e2762b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e2762f:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e27633:	0f be c0             	movsx  eax,al
  e27636:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e27639:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e2763d:	c7 80 8c 00 00 00 03 	mov    DWORD PTR [rax+0x8c],0x3
  e27644:	00 00 00 
  e27647:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e2764b:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e2764f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e27652:	48 83 c0 18          	add    rax,0x18
  e27656:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e27659:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  e2765d:	48 8b 4a 30          	mov    rcx,QWORD PTR [rdx+0x30]
  e27661:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  e27664:	be 48 00 00 00       	mov    esi,0x48
  e27669:	48 89 cf             	mov    rdi,rcx
  e2766c:	ff d0                	call   rax
  e2766e:	85 c0                	test   eax,eax
  e27670:	0f 9f c0             	setg   al
  e27673:	84 c0                	test   al,al
  e27675:	74 1c                	je     e27693
  e27677:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e2767b:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e2767f:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  e27683:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  e27686:	be 02 00 00 00       	mov    esi,0x2
  e2768b:	48 89 c7             	mov    rdi,rax
  e2768e:	e8 cd bb 87 ff       	call   6a3260
  e27693:	48 83 c4 18          	add    rsp,0x18
  e27697:	5b                   	pop    rbx
  e27698:	c9                   	leave
  e27699:	c3                   	ret
