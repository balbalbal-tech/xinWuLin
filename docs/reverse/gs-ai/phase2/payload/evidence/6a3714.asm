
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006a3714:
  6a3714:	55                   	push   rbp
  6a3715:	48 89 e5             	mov    rbp,rsp
  6a3718:	53                   	push   rbx
  6a3719:	48 81 ec e8 00 00 00 	sub    rsp,0xe8
  6a3720:	48 89 bd 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdi
  6a3727:	89 b5 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],esi
  6a372d:	89 95 40 ff ff ff    	mov    DWORD PTR [rbp-0xc0],edx
  6a3733:	89 8d 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],ecx
  6a3739:	44 89 85 38 ff ff ff 	mov    DWORD PTR [rbp-0xc8],r8d
  6a3740:	44 89 8d 34 ff ff ff 	mov    DWORD PTR [rbp-0xcc],r9d
  6a3747:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  6a374a:	88 85 30 ff ff ff    	mov    BYTE PTR [rbp-0xd0],al
  6a3750:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a3757:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a375a:	48 83 c0 18          	add    rax,0x18
  6a375e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a3761:	8b 95 40 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc0]
  6a3767:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  6a376e:	be 3f 00 00 00       	mov    esi,0x3f
  6a3773:	48 89 cf             	mov    rdi,rcx
  6a3776:	ff d0                	call   rax
  6a3778:	85 c0                	test   eax,eax
  6a377a:	0f 9e c0             	setle  al
  6a377d:	84 c0                	test   al,al
  6a377f:	74 0a                	je     6a378b
  6a3781:	b8 01 00 00 00       	mov    eax,0x1
  6a3786:	e9 5f 07 00 00       	jmp    6a3eea
  6a378b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a3792:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  6a3798:	83 f8 01             	cmp    eax,0x1
  6a379b:	75 0a                	jne    6a37a7
  6a379d:	b8 01 00 00 00       	mov    eax,0x1
  6a37a2:	e9 43 07 00 00       	jmp    6a3eea
  6a37a7:	c7 85 68 ff ff ff ff 	mov    DWORD PTR [rbp-0x98],0xffffffff
  6a37ae:	ff ff ff 
  6a37b1:	c7 85 6c ff ff ff ff 	mov    DWORD PTR [rbp-0x94],0xffffffff
  6a37b8:	ff ff ff 
  6a37bb:	c7 85 70 ff ff ff ff 	mov    DWORD PTR [rbp-0x90],0xffffffff
  6a37c2:	ff ff ff 
  6a37c5:	c7 85 74 ff ff ff ff 	mov    DWORD PTR [rbp-0x8c],0xffffffff
  6a37cc:	ff ff ff 
  6a37cf:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  6a37d5:	83 f8 01             	cmp    eax,0x1
  6a37d8:	74 76                	je     6a3850
  6a37da:	83 f8 02             	cmp    eax,0x2
  6a37dd:	74 7b                	je     6a385a
  6a37df:	85 c0                	test   eax,eax
  6a37e1:	0f 85 ac 01 00 00    	jne    6a3993
  6a37e7:	48 8b 05 da ac 7e 01 	mov    rax,QWORD PTR [rip+0x17eacda]        # 1e8e4c8
  6a37ee:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a37f5:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  6a37fb:	89 d6                	mov    esi,edx
  6a37fd:	48 89 c7             	mov    rdi,rax
  6a3800:	e8 29 7c e1 ff       	call   4bb42e
  6a3805:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6a3809:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  6a380e:	0f 84 89 01 00 00    	je     6a399d
  6a3814:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a3818:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  6a381f:	48 8d 8d 64 ff ff ff 	lea    rcx,[rbp-0x9c]
  6a3826:	48 89 ce             	mov    rsi,rcx
  6a3829:	48 89 c7             	mov    rdi,rax
  6a382c:	e8 59 c4 f5 ff       	call   5ffc8a
  6a3831:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a3835:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a3838:	89 85 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],eax
  6a383e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a3842:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  6a3845:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  6a384b:	e9 4e 01 00 00       	jmp    6a399e
  6a3850:	b8 00 00 00 00       	mov    eax,0x0
  6a3855:	e9 90 06 00 00       	jmp    6a3eea
  6a385a:	48 8b 05 9f a7 7e 01 	mov    rax,QWORD PTR [rip+0x17ea79f]        # 1e8e000
  6a3861:	48 89 c7             	mov    rdi,rax
  6a3864:	e8 69 40 f3 ff       	call   5d78d2
  6a3869:	48 89 c1             	mov    rcx,rax
  6a386c:	8b 85 44 ff ff ff    	mov    eax,DWORD PTR [rbp-0xbc]
  6a3872:	48 63 d0             	movsxd rdx,eax
  6a3875:	48 89 d0             	mov    rax,rdx
  6a3878:	48 c1 e0 03          	shl    rax,0x3
  6a387c:	48 01 d0             	add    rax,rdx
  6a387f:	48 c1 e0 05          	shl    rax,0x5
  6a3883:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a3887:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  6a388b:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  6a3890:	75 0a                	jne    6a389c
  6a3892:	b8 00 00 00 00       	mov    eax,0x0
  6a3897:	e9 4e 06 00 00       	jmp    6a3eea
  6a389c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a38a0:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  6a38a3:	48 8b 05 1e ac 7e 01 	mov    rax,QWORD PTR [rip+0x17eac1e]        # 1e8e4c8
  6a38aa:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a38b1:	89 d6                	mov    esi,edx
  6a38b3:	48 89 c7             	mov    rdi,rax
  6a38b6:	e8 73 7b e1 ff       	call   4bb42e
  6a38bb:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  6a38bf:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  6a38c4:	75 0a                	jne    6a38d0
  6a38c6:	b8 00 00 00 00       	mov    eax,0x0
  6a38cb:	e9 1a 06 00 00       	jmp    6a3eea
  6a38d0:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6a38d4:	48 89 c7             	mov    rdi,rax
  6a38d7:	e8 ee 65 e1 ff       	call   4b9eca
  6a38dc:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  6a38e0:	8b 52 50             	mov    edx,DWORD PTR [rdx+0x50]
  6a38e3:	39 d0                	cmp    eax,edx
  6a38e5:	0f 95 c0             	setne  al
  6a38e8:	84 c0                	test   al,al
  6a38ea:	74 0a                	je     6a38f6
  6a38ec:	b8 00 00 00 00       	mov    eax,0x0
  6a38f1:	e9 f4 05 00 00       	jmp    6a3eea
  6a38f6:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a38fd:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  6a3900:	83 f8 02             	cmp    eax,0x2
  6a3903:	75 39                	jne    6a393e
  6a3905:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6a3909:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  6a3910:	48 8d 8d 64 ff ff ff 	lea    rcx,[rbp-0x9c]
  6a3917:	48 89 ce             	mov    rsi,rcx
  6a391a:	48 89 c7             	mov    rdi,rax
  6a391d:	e8 68 c3 f5 ff       	call   5ffc8a
  6a3922:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6a3926:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a3929:	89 85 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],eax
  6a392f:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6a3933:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  6a3936:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  6a393c:	eb 3a                	jmp    6a3978
  6a393e:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  6a3945:	48 8d 8d 64 ff ff ff 	lea    rcx,[rbp-0x9c]
  6a394c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a3950:	48 89 ce             	mov    rsi,rcx
  6a3953:	48 89 c7             	mov    rdi,rax
  6a3956:	e8 59 41 f3 ff       	call   5d7ab4
  6a395b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a395f:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  6a3962:	89 85 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],eax
  6a3968:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a396c:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  6a3972:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  6a3978:	8b 85 44 ff ff ff    	mov    eax,DWORD PTR [rbp-0xbc]
  6a397e:	89 85 68 ff ff ff    	mov    DWORD PTR [rbp-0x98],eax
  6a3984:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a3988:	8b 40 4c             	mov    eax,DWORD PTR [rax+0x4c]
  6a398b:	89 85 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],eax
  6a3991:	eb 0b                	jmp    6a399e
  6a3993:	b8 00 00 00 00       	mov    eax,0x0
  6a3998:	e9 4d 05 00 00       	jmp    6a3eea
  6a399d:	90                   	nop
  6a399e:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a39a5:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6a39a8:	83 f8 01             	cmp    eax,0x1
  6a39ab:	75 51                	jne    6a39fe
  6a39ad:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  6a39b3:	83 f8 ff             	cmp    eax,0xffffffff
  6a39b6:	75 46                	jne    6a39fe
  6a39b8:	8b 95 38 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc8]
  6a39be:	48 8b 05 03 ab 7e 01 	mov    rax,QWORD PTR [rip+0x17eab03]        # 1e8e4c8
  6a39c5:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a39cc:	89 d6                	mov    esi,edx
  6a39ce:	48 89 c7             	mov    rdi,rax
  6a39d1:	e8 58 7a e1 ff       	call   4bb42e
  6a39d6:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  6a39da:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  6a39df:	74 1d                	je     6a39fe
  6a39e1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6a39e5:	48 8d 95 38 ff ff ff 	lea    rdx,[rbp-0xc8]
  6a39ec:	48 8d 8d 3c ff ff ff 	lea    rcx,[rbp-0xc4]
  6a39f3:	48 89 ce             	mov    rsi,rcx
  6a39f6:	48 89 c7             	mov    rdi,rax
  6a39f9:	e8 8c c2 f5 ff       	call   5ffc8a
  6a39fe:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  6a3a04:	83 f8 ff             	cmp    eax,0xffffffff
  6a3a07:	75 54                	jne    6a3a5d
  6a3a09:	8b 95 38 ff ff ff    	mov    edx,DWORD PTR [rbp-0xc8]
  6a3a0f:	48 8b 05 b2 aa 7e 01 	mov    rax,QWORD PTR [rip+0x17eaab2]        # 1e8e4c8
  6a3a16:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a3a1d:	89 d6                	mov    esi,edx
  6a3a1f:	48 89 c7             	mov    rdi,rax
  6a3a22:	e8 07 7a e1 ff       	call   4bb42e
  6a3a27:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6a3a2b:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  6a3a30:	74 43                	je     6a3a75
  6a3a32:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a3a36:	48 8d 95 58 ff ff ff 	lea    rdx,[rbp-0xa8]
  6a3a3d:	48 8d 8d 5c ff ff ff 	lea    rcx,[rbp-0xa4]
  6a3a44:	48 89 ce             	mov    rsi,rcx
  6a3a47:	48 89 c7             	mov    rdi,rax
  6a3a4a:	e8 3b c2 f5 ff       	call   5ffc8a
  6a3a4f:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  6a3a55:	89 85 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],eax
  6a3a5b:	eb 18                	jmp    6a3a75
  6a3a5d:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  6a3a63:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  6a3a69:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  6a3a6f:	89 85 58 ff ff ff    	mov    DWORD PTR [rbp-0xa8],eax
  6a3a75:	8b 95 64 ff ff ff    	mov    edx,DWORD PTR [rbp-0x9c]
  6a3a7b:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  6a3a81:	39 c2                	cmp    edx,eax
  6a3a83:	75 4f                	jne    6a3ad4
  6a3a85:	8b 95 60 ff ff ff    	mov    edx,DWORD PTR [rbp-0xa0]
  6a3a8b:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  6a3a91:	39 c2                	cmp    edx,eax
  6a3a93:	75 3f                	jne    6a3ad4
  6a3a95:	48 8b 05 2c aa 7e 01 	mov    rax,QWORD PTR [rip+0x17eaa2c]        # 1e8e4c8
  6a3a9c:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a3aa3:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  6a3aa9:	89 d6                	mov    esi,edx
  6a3aab:	48 89 c7             	mov    rdi,rax
  6a3aae:	e8 7b 79 e1 ff       	call   4bb42e
  6a3ab3:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  6a3ab7:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  6a3abc:	74 57                	je     6a3b15
  6a3abe:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6a3ac2:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  6a3ac9:	0f be c0             	movsx  eax,al
  6a3acc:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  6a3ad2:	eb 42                	jmp    6a3b16
  6a3ad4:	8b 8d 58 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xa8]
  6a3ada:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  6a3ae0:	8b 9d 60 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xa0]
  6a3ae6:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  6a3aec:	89 de                	mov    esi,ebx
  6a3aee:	89 c7                	mov    edi,eax
  6a3af0:	e8 8c 32 e7 ff       	call   516d81
  6a3af5:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  6a3afb:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  6a3b01:	be 40 00 00 00       	mov    esi,0x40
  6a3b06:	89 c7                	mov    edi,eax
  6a3b08:	e8 ce 33 e7 ff       	call   516edb
  6a3b0d:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  6a3b13:	eb 01                	jmp    6a3b16
  6a3b15:	90                   	nop
  6a3b16:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a3b1d:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  6a3b20:	83 f8 01             	cmp    eax,0x1
  6a3b23:	74 24                	je     6a3b49
  6a3b25:	83 f8 01             	cmp    eax,0x1
  6a3b28:	7f 06                	jg     6a3b30
  6a3b2a:	85 c0                	test   eax,eax
  6a3b2c:	74 07                	je     6a3b35
  6a3b2e:	eb 2d                	jmp    6a3b5d
  6a3b30:	83 f8 03             	cmp    eax,0x3
  6a3b33:	7f 28                	jg     6a3b5d
  6a3b35:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  6a3b3b:	89 45 80             	mov    DWORD PTR [rbp-0x80],eax
  6a3b3e:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  6a3b44:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  6a3b47:	eb 1e                	jmp    6a3b67
  6a3b49:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  6a3b4f:	89 45 80             	mov    DWORD PTR [rbp-0x80],eax
  6a3b52:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  6a3b58:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  6a3b5b:	eb 0a                	jmp    6a3b67
  6a3b5d:	b8 00 00 00 00       	mov    eax,0x0
  6a3b62:	e9 83 03 00 00       	jmp    6a3eea
  6a3b67:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a3b6e:	8b 40 78             	mov    eax,DWORD PTR [rax+0x78]
  6a3b71:	83 f8 04             	cmp    eax,0x4
  6a3b74:	0f 87 a7 01 00 00    	ja     6a3d21
  6a3b7a:	89 c0                	mov    eax,eax
  6a3b7c:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6a3b83:	00 
  6a3b84:	48 8d 05 b9 05 d1 00 	lea    rax,[rip+0xd105b9]        # 13b4144
  6a3b8b:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  6a3b8e:	48 63 d0             	movsxd rdx,eax
  6a3b91:	48 8d 05 ac 05 d1 00 	lea    rax,[rip+0xd105ac]        # 13b4144
  6a3b98:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a3b9c:	ff e0                	jmp    rax
  6a3b9e:	0f b6 b5 30 ff ff ff 	movzx  esi,BYTE PTR [rbp-0xd0]
  6a3ba5:	44 8b 85 44 ff ff ff 	mov    r8d,DWORD PTR [rbp-0xbc]
  6a3bac:	8b bd 40 ff ff ff    	mov    edi,DWORD PTR [rbp-0xc0]
  6a3bb2:	8b 8d 78 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x88]
  6a3bb8:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  6a3bbb:	8b 5d 80             	mov    ebx,DWORD PTR [rbp-0x80]
  6a3bbe:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a3bc5:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  6a3bc9:	8b b5 6c ff ff ff    	mov    esi,DWORD PTR [rbp-0x94]
  6a3bcf:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  6a3bd3:	8b b5 68 ff ff ff    	mov    esi,DWORD PTR [rbp-0x98]
  6a3bd9:	89 34 24             	mov    DWORD PTR [rsp],esi
  6a3bdc:	45 89 c1             	mov    r9d,r8d
  6a3bdf:	41 89 f8             	mov    r8d,edi
  6a3be2:	89 de                	mov    esi,ebx
  6a3be4:	48 89 c7             	mov    rdi,rax
  6a3be7:	e8 08 03 00 00       	call   6a3ef4
  6a3bec:	e9 3a 01 00 00       	jmp    6a3d2b
  6a3bf1:	44 8b 85 44 ff ff ff 	mov    r8d,DWORD PTR [rbp-0xbc]
  6a3bf8:	8b bd 40 ff ff ff    	mov    edi,DWORD PTR [rbp-0xc0]
  6a3bfe:	8b 8d 78 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x88]
  6a3c04:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  6a3c07:	8b 5d 80             	mov    ebx,DWORD PTR [rbp-0x80]
  6a3c0a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a3c11:	8b b5 6c ff ff ff    	mov    esi,DWORD PTR [rbp-0x94]
  6a3c17:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  6a3c1b:	8b b5 68 ff ff ff    	mov    esi,DWORD PTR [rbp-0x98]
  6a3c21:	89 34 24             	mov    DWORD PTR [rsp],esi
  6a3c24:	45 89 c1             	mov    r9d,r8d
  6a3c27:	41 89 f8             	mov    r8d,edi
  6a3c2a:	89 de                	mov    esi,ebx
  6a3c2c:	48 89 c7             	mov    rdi,rax
  6a3c2f:	e8 c6 04 00 00       	call   6a40fa
  6a3c34:	e9 f2 00 00 00       	jmp    6a3d2b
  6a3c39:	44 8b 85 44 ff ff ff 	mov    r8d,DWORD PTR [rbp-0xbc]
  6a3c40:	8b bd 40 ff ff ff    	mov    edi,DWORD PTR [rbp-0xc0]
  6a3c46:	8b 8d 78 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x88]
  6a3c4c:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  6a3c4f:	8b 5d 80             	mov    ebx,DWORD PTR [rbp-0x80]
  6a3c52:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a3c59:	8b b5 6c ff ff ff    	mov    esi,DWORD PTR [rbp-0x94]
  6a3c5f:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  6a3c63:	8b b5 68 ff ff ff    	mov    esi,DWORD PTR [rbp-0x98]
  6a3c69:	89 34 24             	mov    DWORD PTR [rsp],esi
  6a3c6c:	45 89 c1             	mov    r9d,r8d
  6a3c6f:	41 89 f8             	mov    r8d,edi
  6a3c72:	89 de                	mov    esi,ebx
  6a3c74:	48 89 c7             	mov    rdi,rax
  6a3c77:	e8 d6 05 00 00       	call   6a4252
  6a3c7c:	e9 aa 00 00 00       	jmp    6a3d2b
  6a3c81:	0f b6 b5 30 ff ff ff 	movzx  esi,BYTE PTR [rbp-0xd0]
  6a3c88:	44 8b 85 44 ff ff ff 	mov    r8d,DWORD PTR [rbp-0xbc]
  6a3c8f:	8b bd 40 ff ff ff    	mov    edi,DWORD PTR [rbp-0xc0]
  6a3c95:	8b 8d 78 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x88]
  6a3c9b:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  6a3c9e:	8b 5d 80             	mov    ebx,DWORD PTR [rbp-0x80]
  6a3ca1:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a3ca8:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  6a3cac:	8b b5 6c ff ff ff    	mov    esi,DWORD PTR [rbp-0x94]
  6a3cb2:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  6a3cb6:	8b b5 68 ff ff ff    	mov    esi,DWORD PTR [rbp-0x98]
  6a3cbc:	89 34 24             	mov    DWORD PTR [rsp],esi
  6a3cbf:	45 89 c1             	mov    r9d,r8d
  6a3cc2:	41 89 f8             	mov    r8d,edi
  6a3cc5:	89 de                	mov    esi,ebx
  6a3cc7:	48 89 c7             	mov    rdi,rax
  6a3cca:	e8 0d 09 00 00       	call   6a45dc
  6a3ccf:	eb 5a                	jmp    6a3d2b
  6a3cd1:	0f b6 b5 30 ff ff ff 	movzx  esi,BYTE PTR [rbp-0xd0]
  6a3cd8:	44 8b 85 44 ff ff ff 	mov    r8d,DWORD PTR [rbp-0xbc]
  6a3cdf:	8b bd 40 ff ff ff    	mov    edi,DWORD PTR [rbp-0xc0]
  6a3ce5:	8b 8d 78 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x88]
  6a3ceb:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  6a3cee:	8b 5d 80             	mov    ebx,DWORD PTR [rbp-0x80]
  6a3cf1:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  6a3cf8:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  6a3cfc:	8b b5 6c ff ff ff    	mov    esi,DWORD PTR [rbp-0x94]
  6a3d02:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  6a3d06:	8b b5 68 ff ff ff    	mov    esi,DWORD PTR [rbp-0x98]
  6a3d0c:	89 34 24             	mov    DWORD PTR [rsp],esi
  6a3d0f:	45 89 c1             	mov    r9d,r8d
  6a3d12:	41 89 f8             	mov    r8d,edi
  6a3d15:	89 de                	mov    esi,ebx
  6a3d17:	48 89 c7             	mov    rdi,rax
  6a3d1a:	e8 79 0a 00 00       	call   6a4798
  6a3d1f:	eb 0a                	jmp    6a3d2b
  6a3d21:	b8 00 00 00 00       	mov    eax,0x0
  6a3d26:	e9 bf 01 00 00       	jmp    6a3eea
  6a3d2b:	48 8b 05 96 a7 7e 01 	mov    rax,QWORD PTR [rip+0x17ea796]        # 1e8e4c8
  6a3d32:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a3d39:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  6a3d3f:	89 d6                	mov    esi,edx
  6a3d41:	48 89 c7             	mov    rdi,rax
  6a3d44:	e8 e5 76 e1 ff       	call   4bb42e
  6a3d49:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
  6a3d4d:	48 83 7d 88 00       	cmp    QWORD PTR [rbp-0x78],0x0
  6a3d52:	0f 84 8d 01 00 00    	je     6a3ee5
  6a3d58:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a3d5c:	48 89 c7             	mov    rdi,rax
  6a3d5f:	e8 30 be f5 ff       	call   5ffb94
  6a3d64:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6a3d68:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6a3d6d:	0f 84 72 01 00 00    	je     6a3ee5
  6a3d73:	c7 45 cc 35 00 00 00 	mov    DWORD PTR [rbp-0x34],0x35
  6a3d7a:	c7 45 d0 3a 00 00 00 	mov    DWORD PTR [rbp-0x30],0x3a
  6a3d81:	e9 3f 01 00 00       	jmp    6a3ec5
  6a3d86:	8b 85 40 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc0]
  6a3d8c:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6a3d8f:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  6a3d96:	48 63 da             	movsxd rbx,edx
  6a3d99:	48 63 d0             	movsxd rdx,eax
  6a3d9c:	48 89 d0             	mov    rax,rdx
  6a3d9f:	48 c1 e0 02          	shl    rax,0x2
  6a3da3:	48 01 d0             	add    rax,rdx
  6a3da6:	48 01 c0             	add    rax,rax
  6a3da9:	48 01 d0             	add    rax,rdx
  6a3dac:	48 c1 e0 03          	shl    rax,0x3
  6a3db0:	48 01 d8             	add    rax,rbx
  6a3db3:	48 83 c0 24          	add    rax,0x24
  6a3db7:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  6a3dbb:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a3dbe:	8b 85 40 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc0]
  6a3dc4:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6a3dc7:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  6a3dce:	48 63 da             	movsxd rbx,edx
  6a3dd1:	48 63 d0             	movsxd rdx,eax
  6a3dd4:	48 89 d0             	mov    rax,rdx
  6a3dd7:	48 c1 e0 02          	shl    rax,0x2
  6a3ddb:	48 01 d0             	add    rax,rdx
  6a3dde:	48 01 c0             	add    rax,rax
  6a3de1:	48 01 d0             	add    rax,rdx
  6a3de4:	48 c1 e0 03          	shl    rax,0x3
  6a3de8:	48 01 d8             	add    rax,rbx
  6a3deb:	48 83 c0 24          	add    rax,0x24
  6a3def:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  6a3df3:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  6a3df6:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  6a3dfa:	0f 84 bd 00 00 00    	je     6a3ebd
  6a3e00:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6a3e04:	0f 8e b3 00 00 00    	jle    6a3ebd
  6a3e0a:	81 7d d4 ff ff 00 00 	cmp    DWORD PTR [rbp-0x2c],0xffff
  6a3e11:	7e 08                	jle    6a3e1b
  6a3e13:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6a3e16:	c1 e8 10             	shr    eax,0x10
  6a3e19:	eb 05                	jmp    6a3e20
  6a3e1b:	b8 03 00 00 00       	mov    eax,0x3
  6a3e20:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6a3e23:	83 7d dc 0b          	cmp    DWORD PTR [rbp-0x24],0xb
  6a3e27:	74 0a                	je     6a3e33
  6a3e29:	83 7d dc 0f          	cmp    DWORD PTR [rbp-0x24],0xf
  6a3e2d:	0f 85 8a 00 00 00    	jne    6a3ebd
  6a3e33:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a3e37:	48 05 a8 03 00 00    	add    rax,0x3a8
  6a3e3d:	b9 0c 00 00 00       	mov    ecx,0xc
  6a3e42:	ba 00 00 00 00       	mov    edx,0x0
  6a3e47:	be 01 00 00 00       	mov    esi,0x1
  6a3e4c:	48 89 c7             	mov    rdi,rax
  6a3e4f:	e8 5c 47 0c 00       	call   7685b0
  6a3e54:	89 c2                	mov    edx,eax
  6a3e56:	48 8b 05 6b a6 7e 01 	mov    rax,QWORD PTR [rip+0x17ea66b]        # 1e8e4c8
  6a3e5d:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  6a3e64:	89 d6                	mov    esi,edx
  6a3e66:	48 89 c7             	mov    rdi,rax
  6a3e69:	e8 12 00 e5 ff       	call   4f3e80
  6a3e6e:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6a3e72:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6a3e77:	74 44                	je     6a3ebd
  6a3e79:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a3e7d:	48 89 c7             	mov    rdi,rax
  6a3e80:	e8 39 91 0a 00       	call   74cfbe
  6a3e85:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6a3e88:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a3e8c:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  6a3e93:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6a3e96:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6a3e99:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6a3e9c:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  6a3ea3:	41 89 c9             	mov    r9d,ecx
  6a3ea6:	41 89 d0             	mov    r8d,edx
  6a3ea9:	89 c1                	mov    ecx,eax
  6a3eab:	ba 02 00 00 00       	mov    edx,0x2
  6a3eb0:	be 01 00 00 00       	mov    esi,0x1
  6a3eb5:	48 89 df             	mov    rdi,rbx
  6a3eb8:	e8 61 64 0c 00       	call   76a31e
  6a3ebd:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6a3ec1:	83 45 d0 01          	add    DWORD PTR [rbp-0x30],0x1
  6a3ec5:	83 7d cc 39          	cmp    DWORD PTR [rbp-0x34],0x39
  6a3ec9:	7f 0d                	jg     6a3ed8
  6a3ecb:	83 7d d0 3e          	cmp    DWORD PTR [rbp-0x30],0x3e
  6a3ecf:	7f 07                	jg     6a3ed8
  6a3ed1:	b8 01 00 00 00       	mov    eax,0x1
  6a3ed6:	eb 05                	jmp    6a3edd
  6a3ed8:	b8 00 00 00 00       	mov    eax,0x0
  6a3edd:	84 c0                	test   al,al
  6a3edf:	0f 85 a1 fe ff ff    	jne    6a3d86
  6a3ee5:	b8 01 00 00 00       	mov    eax,0x1
  6a3eea:	48 81 c4 e8 00 00 00 	add    rsp,0xe8
  6a3ef1:	5b                   	pop    rbx
  6a3ef2:	c9                   	leave
  6a3ef3:	c3                   	ret
