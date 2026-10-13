
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a6ee:
  66a6ee:	55                   	push   rbp
  66a6ef:	48 89 e5             	mov    rbp,rsp
  66a6f2:	48 81 ec 10 01 00 00 	sub    rsp,0x110
  66a6f9:	48 89 bd 18 ff ff ff 	mov    QWORD PTR [rbp-0xe8],rdi
  66a700:	89 b5 14 ff ff ff    	mov    DWORD PTR [rbp-0xec],esi
  66a706:	48 89 95 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdx
  66a70d:	89 8d 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],ecx
  66a713:	83 bd 14 ff ff ff 00 	cmp    DWORD PTR [rbp-0xec],0x0
  66a71a:	0f 8e 74 03 00 00    	jle    66aa94
  66a720:	81 bd 14 ff ff ff 07 	cmp    DWORD PTR [rbp-0xec],0x707
  66a727:	07 00 00 
  66a72a:	0f 8f 67 03 00 00    	jg     66aa97
  66a730:	48 8b 05 91 3d 82 01 	mov    rax,QWORD PTR [rip+0x1823d91]        # 1e8e4c8
  66a737:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a73e:	8b 95 14 ff ff ff    	mov    edx,DWORD PTR [rbp-0xec]
  66a744:	89 d6                	mov    esi,edx
  66a746:	48 89 c7             	mov    rdi,rax
  66a749:	e8 ee a7 e6 ff       	call   4d4f3c
  66a74e:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  66a752:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  66a757:	0f 84 3d 03 00 00    	je     66aa9a
  66a75d:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  66a764:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  66a768:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  66a76c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66a770:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66a773:	b9 18 00 00 00       	mov    ecx,0x18
  66a778:	89 c6                	mov    esi,eax
  66a77a:	48 8b 05 0f f8 81 01 	mov    rax,QWORD PTR [rip+0x181f80f]        # 1e89f90
  66a781:	48 89 c7             	mov    rdi,rax
  66a784:	e8 63 01 35 00       	call   9ba8ec
  66a789:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  66a78c:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  66a790:	0f 84 07 03 00 00    	je     66aa9d
  66a796:	0f b6 45 a0          	movzx  eax,BYTE PTR [rbp-0x60]
  66a79a:	0f b6 c0             	movzx  eax,al
  66a79d:	85 c0                	test   eax,eax
  66a79f:	74 0e                	je     66a7af
  66a7a1:	83 f8 01             	cmp    eax,0x1
  66a7a4:	0f 84 76 01 00 00    	je     66a920
  66a7aa:	e9 f5 02 00 00       	jmp    66aaa4
  66a7af:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  66a7b6:	48 89 c7             	mov    rdi,rax
  66a7b9:	e8 68 7e 00 00       	call   672626
  66a7be:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  66a7c5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66a7c9:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66a7cc:	b9 68 00 00 00       	mov    ecx,0x68
  66a7d1:	89 c6                	mov    esi,eax
  66a7d3:	48 8b 05 b6 f7 81 01 	mov    rax,QWORD PTR [rip+0x181f7b6]        # 1e89f90
  66a7da:	48 89 c7             	mov    rdi,rax
  66a7dd:	e8 0a 01 35 00       	call   9ba8ec
  66a7e2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66a7e6:	48 89 c7             	mov    rdi,rax
  66a7e9:	e8 dc f6 e4 ff       	call   4b9eca
  66a7ee:	8b 95 40 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc0]
  66a7f4:	39 d0                	cmp    eax,edx
  66a7f6:	0f 95 c0             	setne  al
  66a7f9:	84 c0                	test   al,al
  66a7fb:	0f 85 9f 02 00 00    	jne    66aaa0
  66a801:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66a805:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66a808:	89 c6                	mov    esi,eax
  66a80a:	48 8b 05 7f f7 81 01 	mov    rax,QWORD PTR [rip+0x181f77f]        # 1e89f90
  66a811:	48 89 c7             	mov    rdi,rax
  66a814:	e8 dd 01 35 00       	call   9ba9f6
  66a819:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  66a820:	8b 95 38 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc8]
  66a826:	48 8b 05 9b 3c 82 01 	mov    rax,QWORD PTR [rip+0x1823c9b]        # 1e8e4c8
  66a82d:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a834:	89 d6                	mov    esi,edx
  66a836:	48 89 c7             	mov    rdi,rax
  66a839:	e8 fe a6 e6 ff       	call   4d4f3c
  66a83e:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  66a842:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  66a847:	75 09                	jne    66a852
  66a849:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  66a850:	eb 22                	jmp    66a874
  66a852:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66a856:	48 89 c7             	mov    rdi,rax
  66a859:	e8 6c f6 e4 ff       	call   4b9eca
  66a85e:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  66a864:	39 d0                	cmp    eax,edx
  66a866:	0f 95 c0             	setne  al
  66a869:	84 c0                	test   al,al
  66a86b:	74 07                	je     66a874
  66a86d:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  66a874:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  66a87b:	48 83 c0 24          	add    rax,0x24
  66a87f:	48 89 c7             	mov    rdi,rax
  66a882:	e8 84 bf 8e 00       	call   f5680b
  66a887:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  66a88a:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  66a891:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  66a895:	74 09                	je     66a8a0
  66a897:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  66a89d:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66a8a0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66a8a4:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66a8a8:	0f b6 c0             	movzx  eax,al
  66a8ab:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  66a8ae:	48 8d 45 98          	lea    rax,[rbp-0x68]
  66a8b2:	48 89 c7             	mov    rdi,rax
  66a8b5:	e8 1e 11 de ff       	call   44b9d8
  66a8ba:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  66a8be:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  66a8c5:	48 29 c2             	sub    rdx,rax
  66a8c8:	8b 85 30 ff ff ff    	mov    eax,DWORD PTR [rbp-0xd0]
  66a8ce:	48 98                	cdqe
  66a8d0:	48 39 c2             	cmp    rdx,rax
  66a8d3:	7e 07                	jle    66a8dc
  66a8d5:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  66a8dc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66a8e0:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  66a8e3:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  66a8e6:	89 4c 24 08          	mov    DWORD PTR [rsp+0x8],ecx
  66a8ea:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  66a8ed:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  66a8f0:	4c 8d 0d 4a 00 d4 00 	lea    r9,[rip+0xd4004a]        # 13aa941
  66a8f7:	41 b8 00 00 00 00    	mov    r8d,0x0
  66a8fd:	48 8d 0d 8c 0a d4 00 	lea    rcx,[rip+0xd40a8c]        # 13ab390
  66a904:	48 89 c6             	mov    rsi,rax
  66a907:	48 8b 05 da 20 82 01 	mov    rax,QWORD PTR [rip+0x18220da]        # 1e8c9e8
  66a90e:	48 89 c7             	mov    rdi,rax
  66a911:	b8 00 00 00 00       	mov    eax,0x0
  66a916:	e8 1f 79 e4 ff       	call   4b223a
  66a91b:	e9 84 01 00 00       	jmp    66aaa4
  66a920:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  66a927:	48 89 c7             	mov    rdi,rax
  66a92a:	e8 f7 7c 00 00       	call   672626
  66a92f:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  66a936:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66a93a:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66a93d:	b9 68 00 00 00       	mov    ecx,0x68
  66a942:	89 c6                	mov    esi,eax
  66a944:	48 8b 05 45 f6 81 01 	mov    rax,QWORD PTR [rip+0x181f645]        # 1e89f90
  66a94b:	48 89 c7             	mov    rdi,rax
  66a94e:	e8 99 ff 34 00       	call   9ba8ec
  66a953:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66a957:	48 89 c7             	mov    rdi,rax
  66a95a:	e8 6b f5 e4 ff       	call   4b9eca
  66a95f:	8b 95 40 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc0]
  66a965:	39 d0                	cmp    eax,edx
  66a967:	0f 95 c0             	setne  al
  66a96a:	84 c0                	test   al,al
  66a96c:	0f 85 31 01 00 00    	jne    66aaa3
  66a972:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66a976:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66a979:	89 c6                	mov    esi,eax
  66a97b:	48 8b 05 0e f6 81 01 	mov    rax,QWORD PTR [rip+0x181f60e]        # 1e89f90
  66a982:	48 89 c7             	mov    rdi,rax
  66a985:	e8 6c 00 35 00       	call   9ba9f6
  66a98a:	c7 45 e4 01 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x1
  66a991:	8b 95 38 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc8]
  66a997:	48 8b 05 2a 3b 82 01 	mov    rax,QWORD PTR [rip+0x1823b2a]        # 1e8e4c8
  66a99e:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a9a5:	89 d6                	mov    esi,edx
  66a9a7:	48 89 c7             	mov    rdi,rax
  66a9aa:	e8 8d a5 e6 ff       	call   4d4f3c
  66a9af:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66a9b3:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66a9b8:	75 09                	jne    66a9c3
  66a9ba:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  66a9c1:	eb 22                	jmp    66a9e5
  66a9c3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a9c7:	48 89 c7             	mov    rdi,rax
  66a9ca:	e8 fb f4 e4 ff       	call   4b9eca
  66a9cf:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  66a9d5:	39 d0                	cmp    eax,edx
  66a9d7:	0f 95 c0             	setne  al
  66a9da:	84 c0                	test   al,al
  66a9dc:	74 07                	je     66a9e5
  66a9de:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  66a9e5:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  66a9ec:	48 83 c0 24          	add    rax,0x24
  66a9f0:	48 89 c7             	mov    rdi,rax
  66a9f3:	e8 13 be 8e 00       	call   f5680b
  66a9f8:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  66a9fb:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  66aa02:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  66aa06:	74 09                	je     66aa11
  66aa08:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  66aa0e:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  66aa11:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66aa15:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66aa19:	0f b6 c0             	movzx  eax,al
  66aa1c:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  66aa1f:	48 8d 45 90          	lea    rax,[rbp-0x70]
  66aa23:	48 89 c7             	mov    rdi,rax
  66aa26:	e8 ad 0f de ff       	call   44b9d8
  66aa2b:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  66aa2f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  66aa36:	48 29 c2             	sub    rdx,rax
  66aa39:	8b 85 30 ff ff ff    	mov    eax,DWORD PTR [rbp-0xd0]
  66aa3f:	48 98                	cdqe
  66aa41:	48 39 c2             	cmp    rdx,rax
  66aa44:	7e 0d                	jle    66aa53
  66aa46:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  66aa4a:	74 07                	je     66aa53
  66aa4c:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  66aa53:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66aa57:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  66aa5a:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  66aa5d:	89 4c 24 08          	mov    DWORD PTR [rsp+0x8],ecx
  66aa61:	8b 4d f8             	mov    ecx,DWORD PTR [rbp-0x8]
  66aa64:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  66aa67:	4c 8d 0d d3 fe d3 00 	lea    r9,[rip+0xd3fed3]        # 13aa941
  66aa6e:	41 b8 00 00 00 00    	mov    r8d,0x0
  66aa74:	48 8d 0d 1c 09 d4 00 	lea    rcx,[rip+0xd4091c]        # 13ab397
  66aa7b:	48 89 c6             	mov    rsi,rax
  66aa7e:	48 8b 05 63 1f 82 01 	mov    rax,QWORD PTR [rip+0x1821f63]        # 1e8c9e8
  66aa85:	48 89 c7             	mov    rdi,rax
  66aa88:	b8 00 00 00 00       	mov    eax,0x0
  66aa8d:	e8 a8 77 e4 ff       	call   4b223a
  66aa92:	eb 10                	jmp    66aaa4
  66aa94:	90                   	nop
  66aa95:	eb 0d                	jmp    66aaa4
  66aa97:	90                   	nop
  66aa98:	eb 0a                	jmp    66aaa4
  66aa9a:	90                   	nop
  66aa9b:	eb 07                	jmp    66aaa4
  66aa9d:	90                   	nop
  66aa9e:	eb 04                	jmp    66aaa4
  66aaa0:	90                   	nop
  66aaa1:	eb 01                	jmp    66aaa4
  66aaa3:	90                   	nop
  66aaa4:	c9                   	leave
  66aaa5:	c3                   	ret
