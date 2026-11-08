  61a6a6:	55                   	push   rbp
  61a6a7:	48 89 e5             	mov    rbp,rsp
  61a6aa:	41 54                	push   r12
  61a6ac:	53                   	push   rbx
  61a6ad:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
  61a6b4:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  61a6bb:	48 89 b5 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rsi
  61a6c2:	48 89 95 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdx
  61a6c9:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  61a6d0:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a6d7:	48 89 c7             	mov    rdi,rax
  61a6da:	e8 63 fe ff ff       	call   61a542
  61a6df:	48 39 c3             	cmp    rbx,rax
  61a6e2:	0f 94 c0             	sete   al
  61a6e5:	84 c0                	test   al,al
  61a6e7:	0f 84 ee 00 00 00    	je     61a7db
  61a6ed:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a6f4:	48 89 c7             	mov    rdi,rax
  61a6f7:	e8 ee f9 ff ff       	call   61a0ea
  61a6fc:	48 85 c0             	test   rax,rax
  61a6ff:	74 56                	je     61a757
  61a701:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  61a708:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  61a70c:	48 89 d6             	mov    rsi,rdx
  61a70f:	48 89 c7             	mov    rdi,rax
  61a712:	e8 23 1b 00 00       	call   61c23a
  61a717:	48 89 c3             	mov    rbx,rax
  61a71a:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a721:	48 89 c7             	mov    rdi,rax
  61a724:	e8 23 1b 00 00       	call   61c24c
  61a729:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61a72c:	48 89 c7             	mov    rdi,rax
  61a72f:	e8 b2 fe ff ff       	call   61a5e6
  61a734:	48 89 c1             	mov    rcx,rax
  61a737:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a73e:	48 89 da             	mov    rdx,rbx
  61a741:	48 89 ce             	mov    rsi,rcx
  61a744:	48 89 c7             	mov    rdi,rax
  61a747:	e8 5c 2c e4 ff       	call   45d3a8
  61a74c:	84 c0                	test   al,al
  61a74e:	74 07                	je     61a757
  61a750:	b8 01 00 00 00       	mov    eax,0x1
  61a755:	eb 05                	jmp    61a75c
  61a757:	b8 00 00 00 00       	mov    eax,0x0
  61a75c:	84 c0                	test   al,al
  61a75e:	74 32                	je     61a792
  61a760:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a767:	48 89 c7             	mov    rdi,rax
  61a76a:	e8 dd 1a 00 00       	call   61c24c
  61a76f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  61a772:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  61a779:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a780:	be 00 00 00 00       	mov    esi,0x0
  61a785:	48 89 c7             	mov    rdi,rax
  61a788:	e8 d1 1a 00 00       	call   61c25e
  61a78d:	e9 c8 03 00 00       	jmp    61ab5a
  61a792:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  61a799:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a7a0:	48 89 d6             	mov    rsi,rdx
  61a7a3:	48 89 c7             	mov    rdi,rax
  61a7a6:	e8 97 1b 00 00       	call   61c342
  61a7ab:	48 89 c1             	mov    rcx,rax
  61a7ae:	89 d0                	mov    eax,edx
  61a7b0:	48 89 8d 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rcx
  61a7b7:	89 85 48 ff ff ff    	mov    DWORD PTR [rbp-0xb8],eax
  61a7bd:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  61a7c4:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  61a7c8:	0f b6 85 48 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xb8]
  61a7cf:	88 45 98             	mov    BYTE PTR [rbp-0x68],al
  61a7d2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  61a7d6:	e9 7f 03 00 00       	jmp    61ab5a
  61a7db:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  61a7e2:	48 89 c7             	mov    rdi,rax
  61a7e5:	e8 fc fd ff ff       	call   61a5e6
  61a7ea:	48 89 c3             	mov    rbx,rax
  61a7ed:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  61a7f4:	48 8d 45 ae          	lea    rax,[rbp-0x52]
  61a7f8:	48 89 d6             	mov    rsi,rdx
  61a7fb:	48 89 c7             	mov    rdi,rax
  61a7fe:	e8 37 1a 00 00       	call   61c23a
  61a803:	48 89 c1             	mov    rcx,rax
  61a806:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a80d:	48 89 da             	mov    rdx,rbx
  61a810:	48 89 ce             	mov    rsi,rcx
  61a813:	48 89 c7             	mov    rdi,rax
  61a816:	e8 8d 2b e4 ff       	call   45d3a8
  61a81b:	84 c0                	test   al,al
  61a81d:	0f 84 71 01 00 00    	je     61a994
  61a823:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  61a82a:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  61a82e:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  61a835:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a83c:	48 89 c7             	mov    rdi,rax
  61a83f:	e8 70 1d 00 00       	call   61c5b4
  61a844:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61a847:	48 39 c3             	cmp    rbx,rax
  61a84a:	0f 94 c0             	sete   al
  61a84d:	84 c0                	test   al,al
  61a84f:	74 48                	je     61a899
  61a851:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a858:	48 89 c7             	mov    rdi,rax
  61a85b:	e8 54 1d 00 00       	call   61c5b4
  61a860:	4c 8b 20             	mov    r12,QWORD PTR [rax]
  61a863:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a86a:	48 89 c7             	mov    rdi,rax
  61a86d:	e8 42 1d 00 00       	call   61c5b4
  61a872:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  61a875:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  61a87c:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a883:	48 89 d1             	mov    rcx,rdx
  61a886:	4c 89 e2             	mov    rdx,r12
  61a889:	48 89 de             	mov    rsi,rbx
  61a88c:	48 89 c7             	mov    rdi,rax
  61a88f:	e8 ca 19 00 00       	call   61c25e
  61a894:	e9 c1 02 00 00       	jmp    61ab5a
  61a899:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  61a8a0:	48 8d 45 af          	lea    rax,[rbp-0x51]
  61a8a4:	48 89 d6             	mov    rsi,rdx
  61a8a7:	48 89 c7             	mov    rdi,rax
  61a8aa:	e8 8b 19 00 00       	call   61c23a
  61a8af:	48 89 c3             	mov    rbx,rax
  61a8b2:	48 8d 45 80          	lea    rax,[rbp-0x80]
  61a8b6:	48 89 c7             	mov    rdi,rax
  61a8b9:	e8 08 1d 00 00       	call   61c5c6
  61a8be:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61a8c1:	48 89 c7             	mov    rdi,rax
  61a8c4:	e8 1d fd ff ff       	call   61a5e6
  61a8c9:	48 89 c1             	mov    rcx,rax
  61a8cc:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a8d3:	48 89 da             	mov    rdx,rbx
  61a8d6:	48 89 ce             	mov    rsi,rcx
  61a8d9:	48 89 c7             	mov    rdi,rax
  61a8dc:	e8 c7 2a e4 ff       	call   45d3a8
  61a8e1:	84 c0                	test   al,al
  61a8e3:	74 66                	je     61a94b
  61a8e5:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  61a8e9:	48 89 c7             	mov    rdi,rax
  61a8ec:	e8 fd 1c 00 00       	call   61c5ee
  61a8f1:	48 85 c0             	test   rax,rax
  61a8f4:	0f 94 c0             	sete   al
  61a8f7:	84 c0                	test   al,al
  61a8f9:	74 24                	je     61a91f
  61a8fb:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  61a8ff:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  61a906:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a90d:	be 00 00 00 00       	mov    esi,0x0
  61a912:	48 89 c7             	mov    rdi,rax
  61a915:	e8 44 19 00 00       	call   61c25e
  61a91a:	e9 3b 02 00 00       	jmp    61ab5a
  61a91f:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  61a926:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  61a92d:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  61a934:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a93b:	48 89 de             	mov    rsi,rbx
  61a93e:	48 89 c7             	mov    rdi,rax
  61a941:	e8 18 19 00 00       	call   61c25e
  61a946:	e9 0f 02 00 00       	jmp    61ab5a
  61a94b:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  61a952:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a959:	48 89 d6             	mov    rsi,rdx
  61a95c:	48 89 c7             	mov    rdi,rax
  61a95f:	e8 de 19 00 00       	call   61c342
  61a964:	48 89 c1             	mov    rcx,rax
  61a967:	89 d0                	mov    eax,edx
  61a969:	48 89 8d 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rcx
  61a970:	89 85 48 ff ff ff    	mov    DWORD PTR [rbp-0xb8],eax
  61a976:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  61a97d:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  61a981:	0f b6 85 48 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xb8]
  61a988:	88 45 b8             	mov    BYTE PTR [rbp-0x48],al
  61a98b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  61a98f:	e9 c6 01 00 00       	jmp    61ab5a
  61a994:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  61a99b:	48 8d 45 ce          	lea    rax,[rbp-0x32]
  61a99f:	48 89 d6             	mov    rsi,rdx
  61a9a2:	48 89 c7             	mov    rdi,rax
  61a9a5:	e8 90 18 00 00       	call   61c23a
  61a9aa:	48 89 c3             	mov    rbx,rax
  61a9ad:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  61a9b4:	48 89 c7             	mov    rdi,rax
  61a9b7:	e8 2a fc ff ff       	call   61a5e6
  61a9bc:	48 89 c1             	mov    rcx,rax
  61a9bf:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a9c6:	48 89 da             	mov    rdx,rbx
  61a9c9:	48 89 ce             	mov    rsi,rcx
  61a9cc:	48 89 c7             	mov    rdi,rax
  61a9cf:	e8 d4 29 e4 ff       	call   45d3a8
  61a9d4:	84 c0                	test   al,al
  61a9d6:	0f 84 61 01 00 00    	je     61ab3d
  61a9dc:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  61a9e3:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  61a9ea:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  61a9f1:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61a9f8:	48 89 c7             	mov    rdi,rax
  61a9fb:	e8 4c 18 00 00       	call   61c24c
  61aa00:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61aa03:	48 39 c3             	cmp    rbx,rax
  61aa06:	0f 94 c0             	sete   al
  61aa09:	84 c0                	test   al,al
  61aa0b:	74 32                	je     61aa3f
  61aa0d:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61aa14:	48 89 c7             	mov    rdi,rax
  61aa17:	e8 30 18 00 00       	call   61c24c
  61aa1c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  61aa1f:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  61aa26:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61aa2d:	be 00 00 00 00       	mov    esi,0x0
  61aa32:	48 89 c7             	mov    rdi,rax
  61aa35:	e8 24 18 00 00       	call   61c25e
  61aa3a:	e9 1b 01 00 00       	jmp    61ab5a
  61aa3f:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  61aa46:	48 89 c7             	mov    rdi,rax
  61aa49:	e8 b2 1b 00 00       	call   61c600
  61aa4e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61aa51:	48 89 c7             	mov    rdi,rax
  61aa54:	e8 8d fb ff ff       	call   61a5e6
  61aa59:	48 89 c3             	mov    rbx,rax
  61aa5c:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  61aa63:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  61aa67:	48 89 d6             	mov    rsi,rdx
  61aa6a:	48 89 c7             	mov    rdi,rax
  61aa6d:	e8 c8 17 00 00       	call   61c23a
  61aa72:	48 89 c1             	mov    rcx,rax
  61aa75:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61aa7c:	48 89 da             	mov    rdx,rbx
  61aa7f:	48 89 ce             	mov    rsi,rcx
  61aa82:	48 89 c7             	mov    rdi,rax
  61aa85:	e8 1e 29 e4 ff       	call   45d3a8
  61aa8a:	84 c0                	test   al,al
  61aa8c:	74 69                	je     61aaf7
  61aa8e:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  61aa95:	48 89 c7             	mov    rdi,rax
  61aa98:	e8 51 1b 00 00       	call   61c5ee
  61aa9d:	48 85 c0             	test   rax,rax
  61aaa0:	0f 94 c0             	sete   al
  61aaa3:	84 c0                	test   al,al
  61aaa5:	74 27                	je     61aace
  61aaa7:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  61aaae:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  61aab5:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61aabc:	be 00 00 00 00       	mov    esi,0x0
  61aac1:	48 89 c7             	mov    rdi,rax
  61aac4:	e8 95 17 00 00       	call   61c25e
  61aac9:	e9 8c 00 00 00       	jmp    61ab5a
  61aace:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  61aad5:	48 8b 9d 70 ff ff ff 	mov    rbx,QWORD PTR [rbp-0x90]
  61aadc:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  61aae3:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61aaea:	48 89 de             	mov    rsi,rbx
  61aaed:	48 89 c7             	mov    rdi,rax
  61aaf0:	e8 69 17 00 00       	call   61c25e
  61aaf5:	eb 63                	jmp    61ab5a
  61aaf7:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  61aafe:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  61ab05:	48 89 d6             	mov    rsi,rdx
  61ab08:	48 89 c7             	mov    rdi,rax
  61ab0b:	e8 32 18 00 00       	call   61c342
  61ab10:	48 89 c1             	mov    rcx,rax
  61ab13:	89 d0                	mov    eax,edx
  61ab15:	48 89 8d 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rcx
  61ab1c:	89 85 48 ff ff ff    	mov    DWORD PTR [rbp-0xb8],eax
  61ab22:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  61ab29:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  61ab2d:	0f b6 85 48 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xb8]
  61ab34:	88 45 d8             	mov    BYTE PTR [rbp-0x28],al
  61ab37:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  61ab3b:	eb 1d                	jmp    61ab5a
  61ab3d:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  61ab44:	48 89 c2             	mov    rdx,rax
  61ab47:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  61ab4b:	48 89 d6             	mov    rsi,rdx
  61ab4e:	48 89 c7             	mov    rdi,rax
  61ab51:	e8 bc fa ff ff       	call   61a612
  61ab56:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  61ab5a:	48 81 c4 b0 00 00 00 	add    rsp,0xb0
  61ab61:	5b                   	pop    rbx
  61ab62:	41 5c                	pop    r12
  61ab64:	c9                   	leave
  61ab65:	c3                   	ret
